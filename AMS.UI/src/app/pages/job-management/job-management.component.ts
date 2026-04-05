import { ChangeDetectionStrategy, ChangeDetectorRef, Component, OnInit, OnDestroy } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Subscription, timer, lastValueFrom, of } from 'rxjs';
import { timeout, catchError } from 'rxjs/operators';
import { ToastrService } from 'ngx-toastr';
import Swal from 'sweetalert2';
import {
  JobRecurringService,
  ProcessingJobInfo,
  RecurringJobInfo,
  RunningJobsResponse,
  JobStatusResponse
} from 'src/app/services/background-jobs/job-recurring.service';
import { ScheduleJobRequest } from 'src/app/models/dto/background-jobs/ScheduleJobRequest';

@Component({
  selector: 'app-job-management',
  templateUrl: './job-management.component.html',
  styleUrls: ['./job-management.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class JobManagementComponent implements OnInit, OnDestroy {
  runningJobs: ProcessingJobInfo[] = [];
  recurringJobs: RecurringJobInfo[] = [];

  /** True only on the very first load — shows full-page spinner */
  isInitialLoad = true;
  /** True during background auto-refresh — shows subtle indicator */
  isRefreshing = false;
  isActionLoading = false;

  /** Inline job status panel */
  selectedJobStatus: JobStatusResponse | null = null;
  selectedJobId = '';

  stats = {
    totalRecurring: 0,
    runningNow: 0,
    failed: 0,
    nextRun: '-'
  };

  scheduleForm: FormGroup;
  autoRefreshSub!: Subscription;

  private readonly FORM_DEFAULTS = {
    minutes: '*',
    hours: '*',
    dayOfMonth: '*',
    month: '*',
    dayOfWeek: '*'
  };

  constructor(
    private jobService: JobRecurringService,
    private fb: FormBuilder,
    private cdr: ChangeDetectorRef,
    private toastr: ToastrService
  ) {
    this.scheduleForm = this.fb.group({
      minutes: [this.FORM_DEFAULTS.minutes, Validators.required],
      hours: [this.FORM_DEFAULTS.hours, Validators.required],
      dayOfMonth: [this.FORM_DEFAULTS.dayOfMonth],
      month: [this.FORM_DEFAULTS.month],
      dayOfWeek: [this.FORM_DEFAULTS.dayOfWeek, Validators.required]
    });
  }

  ngOnInit(): void {
    this.setupAutoRefresh();
  }

  ngOnDestroy(): void {
    if (this.autoRefreshSub) {
      this.autoRefreshSub.unsubscribe();
    }
  }

  setupAutoRefresh(): void {
    this.autoRefreshSub = timer(0, 30000).subscribe(() => {
      this.fetchJobs(this.isInitialLoad);
    });
  }

  fetchJobs(initial = false): void {
    if (initial) {
      this.isInitialLoad = true;
    } else {
      this.isRefreshing = true;
    }

    // Hard failsafe: clear spinner after 10s no matter what
    const failsafe = setTimeout(() => {
      if (this.isInitialLoad || this.isRefreshing) {
        this.isInitialLoad = false;
        this.isRefreshing = false;
        this.cdr.markForCheck();
      }
    }, 10000);

    this.jobService.getRunningJobs()
      .pipe(
        timeout(9000),
        catchError(() => of({ processing: [], recurring: [] } as RunningJobsResponse))
      )
      .subscribe({
        next: (res: RunningJobsResponse) => {
          clearTimeout(failsafe);
          this.runningJobs = res?.processing ?? [];
          this.recurringJobs = res?.recurring ?? [];
          this.updateStats();
          this.isInitialLoad = false;
          this.isRefreshing = false;
          this.cdr.markForCheck();
        },
        error: () => {
          clearTimeout(failsafe);
          this.toastr.error('Error loading jobs', 'Error');
          this.isInitialLoad = false;
          this.isRefreshing = false;
          this.cdr.markForCheck();
        }
      });
  }

  updateStats(): void {
    this.stats.runningNow = this.runningJobs.length;
    this.stats.totalRecurring = this.recurringJobs.length;
    this.stats.failed = this.recurringJobs.filter(
      j => j.lastJobState?.toLowerCase() === 'failed'
    ).length;

    let nextRun = '-';
    if (this.recurringJobs.length > 0) {
      const futureDates = this.recurringJobs
        .map(j => j.nextExecution ? new Date(j.nextExecution).getTime() : 0)
        .filter(t => t > Date.now())
        .sort((a, b) => a - b);
      if (futureDates.length > 0) {
        nextRun = new Date(futureDates[0]).toLocaleString();
      }
    }
    this.stats.nextRun = nextRun;
  }

  refresh(): void {
    this.fetchJobs(false);
  }

  // ─── Job actions ─────────────────────────────────────────────────────────────

  async runAll(): Promise<void> {
    const { isConfirmed } = await Swal.fire({
      title: 'Run All Jobs?',
      text: 'This will trigger all recurring jobs immediately.',
      icon: 'question',
      showCancelButton: true,
      confirmButtonText: 'Yes, run all',
      confirmButtonColor: '#009EF7',
      cancelButtonText: 'Cancel'
    });
    if (!isConfirmed) return;

    this.isActionLoading = true;
    this.cdr.markForCheck();
    try {
      const res = await this.jobService.runAllJobs();
      this.toastr.success(res.message || `All ${res.count} jobs triggered successfully`, 'Success');
      this.fetchJobs(false);
    } catch {
      this.toastr.error('Error triggering jobs', 'Error');
    } finally {
      this.isActionLoading = false;
      this.cdr.markForCheck();
    }
  }

  async stopAll(): Promise<void> {
    const { isConfirmed } = await Swal.fire({
      title: 'Stop All Jobs?',
      text: 'Are you sure you want to stop ALL recurring jobs?',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Yes, stop all',
      confirmButtonColor: '#F1416C',
      cancelButtonText: 'Cancel'
    });
    if (!isConfirmed) return;

    this.isActionLoading = true;
    this.cdr.markForCheck();
    try {
      const res = await this.jobService.stopAllJobs();
      this.toastr.success(res.message || `${res.count} jobs stopped successfully`, 'Success');
      this.fetchJobs(false);
    } catch {
      this.toastr.error('Error stopping jobs', 'Error');
    } finally {
      this.isActionLoading = false;
      this.cdr.markForCheck();
    }
  }

  async stopJob(jobId: string): Promise<void> {
    const { isConfirmed } = await Swal.fire({
      title: 'Stop Job?',
      html: `Stop recurring job <strong>${jobId}</strong>?`,
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Yes, stop it',
      confirmButtonColor: '#F1416C',
      cancelButtonText: 'Cancel'
    });
    if (!isConfirmed) return;

    this.isActionLoading = true;
    this.cdr.markForCheck();
    try {
      const res = await this.jobService.stopJob(jobId);
      this.toastr.success(res.message || 'Job stopped successfully', 'Success');
      this.fetchJobs(false);
    } catch {
      this.toastr.error(`Error stopping job ${jobId}`, 'Error');
    } finally {
      this.isActionLoading = false;
      this.cdr.markForCheck();
    }
  }

  async viewStatus(jobId: string): Promise<void> {
    if (this.selectedJobId === jobId) {
      this.selectedJobId = '';
      this.selectedJobStatus = null;
      this.cdr.markForCheck();
      return;
    }
    this.isActionLoading = true;
    this.cdr.markForCheck();
    try {
      const res = await lastValueFrom(this.jobService.getJobStatusById(jobId));
      this.selectedJobId = jobId;
      this.selectedJobStatus = res;
    } catch {
      this.toastr.error('Error fetching job status', 'Error');
    } finally {
      this.isActionLoading = false;
      this.cdr.markForCheck();
    }
  }

  closeStatusPanel(): void {
    this.selectedJobId = '';
    this.selectedJobStatus = null;
    this.cdr.markForCheck();
  }

  async runReportNow(): Promise<void> {
    const { isConfirmed } = await Swal.fire({
      title: 'Generate Report?',
      text: 'This will trigger the report generation job immediately.',
      icon: 'question',
      showCancelButton: true,
      confirmButtonText: 'Yes, generate',
      confirmButtonColor: '#009EF7',
      cancelButtonText: 'Cancel'
    });
    if (!isConfirmed) return;

    this.isActionLoading = true;
    this.cdr.markForCheck();
    try {
      const res = await this.jobService.generateReportNow();
      this.toastr.success(res.sent ? 'Report sent successfully' : 'Report generation triggered', 'Success');
    } catch {
      this.toastr.error('Error triggering report', 'Error');
    } finally {
      this.isActionLoading = false;
      this.cdr.markForCheck();
    }
  }

  async scheduleAlerts(): Promise<void> {
    if (this.scheduleForm.invalid) return;

    const v = this.scheduleForm.value;
    const cronPreview = `${v.minutes} ${v.hours} ${v.dayOfMonth} ${v.month} ${v.dayOfWeek}`;

    const { isConfirmed } = await Swal.fire({
      title: 'Schedule Alerts?',
      html: `Schedule license expiry alerts with cron expression:<br><code style="font-size:1.1rem">${cronPreview}</code>`,
      icon: 'question',
      showCancelButton: true,
      confirmButtonText: 'Yes, schedule',
      confirmButtonColor: '#50CD89',
      cancelButtonText: 'Cancel'
    });
    if (!isConfirmed) return;

    this.isActionLoading = true;
    this.cdr.markForCheck();
    const request: ScheduleJobRequest = this.scheduleForm.value;
    try {
      const res = await this.jobService.scheduleLicenseExpiryAlerts(request);
      this.toastr.success(res.message || 'Alerts scheduled successfully', 'Success');
      this.scheduleForm.reset(this.FORM_DEFAULTS);
    } catch {
      this.toastr.error('Error scheduling alerts', 'Error');
    } finally {
      this.isActionLoading = false;
      this.cdr.markForCheck();
    }
  }

  getBadgeClass(state: string | null | undefined): string {
    switch ((state ?? '').toLowerCase()) {
      case 'succeeded': return 'badge-light-success';
      case 'failed': return 'badge-light-danger';
      case 'processing': return 'badge-light-primary';
      case 'enqueued': return 'badge-light-info';
      default: return 'badge-light-warning';
    }
  }
}
