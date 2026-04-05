import { Component, EventEmitter, Output } from '@angular/core';
import { ICellRendererAngularComp } from 'ag-grid-angular';
import { ICellRendererParams } from 'ag-grid-community';

interface CustomCellRendererParams extends ICellRendererParams {
  onEditModalOpen?: (data: any) => void; // Function to open edit modal
  onItemDelete?: (data: any) => void; // Function to delete an item
}

@Component({
  selector: 'app-action-buttons',
  template: `
    <a class="btn btn-icon cursor-pointer" (click)="handleEditClick()">
      <i class="bi bi-pencil-square text-info fs-4"></i>
    </a>
    <a class="btn btn-icon cursor-pointer" (click)="handleDeleteClick()">
      <i class="bi bi-trash text-danger fs-4"></i>
    </a>
  `,
})
export class ActionButtonsComponent implements ICellRendererAngularComp {
  @Output() editTriggered = new EventEmitter<any>(); // Emit full data
  @Output() deleteTriggered = new EventEmitter<any>(); // Emit full data

  params!: CustomCellRendererParams;

  agInit(params: CustomCellRendererParams): void {
    this.params = params;

    if (!params.onEditModalOpen) {
      console.warn('[ActionButtonsComponent]: Missing onEditModalOpen function.');
    }
    if (!params.onItemDelete) {
      console.warn('[ActionButtonsComponent]: Missing onItemDelete function.');
    }
  }

  handleEditClick(): void {
    if (!this.params.data || !this.params.onEditModalOpen) {
      console.error('[ActionButtonsComponent]: Edit action failed - data or handler is missing.');
      return;
    }

    try {
      this.params.onEditModalOpen(this.params.data);
      this.editTriggered.emit(this.params.data);
    } catch (error) {
      console.error('[ActionButtonsComponent]: Error opening edit modal', error);
      alert('Failed to open edit modal.');
    }
  }

  handleDeleteClick(): void {
    if (!this.params.data || !this.params.onItemDelete) {
      console.error('[ActionButtonsComponent]: Delete action failed - data or handler is missing.');
      return;
    }

    try {
      this.params.onItemDelete(this.params.data);
      this.deleteTriggered.emit(this.params.data);
    } catch (error) {
      console.error('[ActionButtonsComponent]: Error deleting item', error);
      alert('Failed to delete item.');
    }
  }

  refresh(params: CustomCellRendererParams): boolean {
    this.params = params;
    return true;
  }
}
