import { Component, EventEmitter, Output } from '@angular/core';
import { ICellRendererAngularComp } from 'ag-grid-angular';
import { ICellRendererParams } from 'ag-grid-community';
interface CustomCellRendererParams extends ICellRendererParams {
  onHistoryClick?: (data: any) => void;

}

@Component({
  selector: 'app-history-button',
  template: `
   <a class="btn btn-icon cursor-pointer" title="History" (click)="onHistoryClick()">
     <i class="bi bi-clock-history text-info fs-4"></i>
   </a>
  `,
  styles: ``
})

export class HistoryButtonComponent implements ICellRendererAngularComp {

  @Output() historyTriggered = new EventEmitter<any>(); // Emit full data

  params!: CustomCellRendererParams;

  agInit(params: CustomCellRendererParams): void {
    this.params = params;

    if (!params.onHistoryClick) {
      console.warn('[ActionButtonsComponent]: Missing onEditModalOpen function.');
    }

  }

  onHistoryClick() {
    if (!this.params.data || !this.params.onHistoryClick) {
      console.error('[ActionButtonsComponent]: Edit action failed - data or handler is missing.');
      return;
    }

    try {
      this.params.onHistoryClick(this.params.data);
      this.historyTriggered.emit(this.params.data);
    } catch (error) {
      console.error('[ActionButtonsComponent]: Error opening edit modal', error);
      alert('Failed to open edit modal.');
    }
  }

  refresh(params: CustomCellRendererParams): boolean {
    this.params = params;
    return true;
  }
} 
