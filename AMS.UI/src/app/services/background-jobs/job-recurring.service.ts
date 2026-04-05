import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { firstValueFrom, Observable } from 'rxjs';
import { ScheduleJobRequest } from 'src/app/models/dto/background-jobs/ScheduleJobRequest';
import { environment } from 'src/environments/environment';

// GET /api/v1/job-recurring/running-jobs → processing[]
export interface ProcessingJobInfo {
    jobId: string;
    method: string;
    inProcessingState: string;
    serverId: string;
    startedAt: string | null;
}

// GET /api/v1/job-recurring/running-jobs → recurring[]
export interface RecurringJobInfo {
    id: string;
    cron: string;
    queue: string;
    lastExecution: string | null;
    nextExecution: string | null;
    error: string | null;
    lastJobState: string;
}

// GET /api/v1/job-recurring/running-jobs
export interface RunningJobsResponse {
    processing: ProcessingJobInfo[];
    recurring: RecurringJobInfo[];
}

// GET /api/v1/job-recurring/job-status/{jobId}
export interface JobStatusResponse {
    id: string;
    cron: string;
    queue: string;
    lastExecution: string | null;
    nextExecution: string | null;
    lastJobId: string | null;
    lastJobState: string;
    isActive: boolean;
}

// POST /api/v1/job-recurring/stop-job/{jobId}
export interface StopJobResponse {
    message: string;
    jobId: string;
}

// POST /api/v1/job-recurring/stop-all-jobs | run-all-jobs
export interface BulkJobResponse {
    message: string;
    count: number;
}

// POST /api/v1/job-recurring/generate-report
export interface GenerateReportResponse {
    sent: boolean;
}

// POST /api/v1/job-recurring/schedule-license-expiry-alerts
export interface ScheduleJobResponse {
    message: string;
    jobId: string;
    cronExpression: string;
    timeZone: string;
    nextExecution: string;
}

const API_JOB_RECURRING_URL = `${environment.apiBaseUrls.v1}job-recurring`;

@Injectable({
    providedIn: 'root',
})
export class JobRecurringService {
    constructor(private http: HttpClient) { }

    getRunningJobs(): Observable<RunningJobsResponse> {
        return this.http.get<RunningJobsResponse>(`${API_JOB_RECURRING_URL}/running-jobs`);
    }

    getJobStatusById(jobId: string): Observable<JobStatusResponse> {
        return this.http.get<JobStatusResponse>(`${API_JOB_RECURRING_URL}/job-status/${encodeURIComponent(jobId)}`);
    }

    async runAllJobs(): Promise<BulkJobResponse> {
        return firstValueFrom(this.http.post<BulkJobResponse>(`${API_JOB_RECURRING_URL}/run-all-jobs`, {}));
    }

    async stopAllJobs(): Promise<BulkJobResponse> {
        return firstValueFrom(this.http.post<BulkJobResponse>(`${API_JOB_RECURRING_URL}/stop-all-jobs`, {}));
    }

    async stopJob(jobId: string): Promise<StopJobResponse> {
        return firstValueFrom(this.http.post<StopJobResponse>(`${API_JOB_RECURRING_URL}/stop-job/${encodeURIComponent(jobId)}`, {}));
    }

    async generateReportNow(): Promise<GenerateReportResponse> {
        return firstValueFrom(this.http.post<GenerateReportResponse>(`${API_JOB_RECURRING_URL}/generate-report`, {}));
    }

    async scheduleLicenseExpiryAlerts(request: ScheduleJobRequest): Promise<ScheduleJobResponse> {
        return firstValueFrom(this.http.post<ScheduleJobResponse>(`${API_JOB_RECURRING_URL}/schedule-license-expiry-alerts`, request));
    }
}
