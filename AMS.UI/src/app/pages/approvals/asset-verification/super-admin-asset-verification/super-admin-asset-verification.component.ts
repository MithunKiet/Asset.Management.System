import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { AssetVerificationService } from '../asset-verification.service';
import { VerificationDashboard } from '../asset-verification.models';
import { SharedModule } from "src/app/_metronic/shared/shared.module";
import { Modal } from 'bootstrap';

@Component({
  selector: 'app-super-admin-asset-verification',
  standalone: true,
  imports: [CommonModule, FormsModule, SharedModule],
  templateUrl: './super-admin-asset-verification.component.html',
  styleUrl: './super-admin-asset-verification.component.scss'
})
export class SuperAdminAssetVerificationComponent implements OnInit {
  departmentList: any;
  clearAllFilters() {
    throw new Error('Method not implemented.');
  }
  mapSBUToDepartment() {
    throw new Error('Method not implemented.');
  }
  openDisposalModal(): void {

    const modalEl = document.getElementById('requestAllItemsDetails');
    if (modalEl) {
      const modal = new Modal(modalEl, { backdrop: true });
      document.body.appendChild(modalEl);
      modal.show();
    }

  }
  triggerForm = {
    cycleMonth: '',
    openDate: '',
    verificationWindowDays: 5,
    remarks: ''
  };

  verificationCycleId = 0;
  finalizeComments = '';
  dashboard?: VerificationDashboard;

  constructor(
    private verificationService: AssetVerificationService,
    private toastr: ToastrService
  ) { }

  ngOnInit(): void {
    const now = new Date();
    this.triggerForm.cycleMonth = `${now.getFullYear()}-${`${now.getMonth() + 1}`.padStart(2, '0')}`;
  }

  async triggerCycle(): Promise<void> {
    try {
      const payload: any = {
        cycleMonth: this.triggerForm.cycleMonth,
        verificationWindowDays: this.triggerForm.verificationWindowDays,
        remarks: this.triggerForm.remarks
      };

      if (this.triggerForm.openDate) {
        payload.openDate = this.triggerForm.openDate;
      }

      const response = await this.verificationService.triggerCycle(payload);
      if (response.isSucceeded) {
        this.verificationCycleId = response.data.id;
        this.toastr.success(response.message || 'Cycle triggered.');
        await this.loadDashboard();
      } else {
        this.toastr.error(response.message || 'Unable to trigger cycle.');
      }
    } catch {
      this.toastr.error('Failed to trigger cycle.');
    }
  }

  async loadDashboard(): Promise<void> {
    if (!this.verificationCycleId) {
      this.toastr.warning('Please provide a cycle id.');
      return;
    }

    try {
      const response = await this.verificationService.getDashboard(this.verificationCycleId);
      if (response.isSucceeded) {
        this.dashboard = response.data;
      } else {
        this.toastr.error(response.message || 'Unable to load dashboard stats.');
      }
    } catch {
      this.toastr.error('Failed to load dashboard stats.');
    }
  }

  async sendReminder(): Promise<void> {
    try {
      const response = await this.verificationService.sendReminders(this.verificationCycleId || undefined);
      if (response.isSucceeded) {
        this.toastr.success(`Reminder sent to ${response.data} users.`);
      } else {
        this.toastr.error(response.message || 'Reminder dispatch failed.');
      }
    } catch {
      this.toastr.error('Reminder dispatch failed.');
    }
  }

  async finalize(isApproved: boolean): Promise<void> {
    if (!this.verificationCycleId) {
      this.toastr.warning('Cycle id is required for finalization.');
      return;
    }

    try {
      const response = await this.verificationService.finalizeVerification({
        verificationCycleId: this.verificationCycleId,
        isApproved,
        comments: this.finalizeComments
      });

      if (response.isSucceeded) {
        this.toastr.success(response.message || 'Finalization completed.');
        await this.loadDashboard();
      } else {
        this.toastr.error(response.message || 'Finalization failed.');
      }
    } catch {
      this.toastr.error('Finalization failed due to server error.');
    }
  }
}
