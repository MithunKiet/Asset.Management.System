import { Component, EventEmitter, Input, Output } from '@angular/core';
import { ICellRendererAngularComp } from 'ag-grid-angular';
import { ICellRendererParams } from 'ag-grid-community';

@Component({
  selector: 'app-delete-button',
  template: `
    <a class="btn btn-icon cursor-pointer" (click)="onDelete()">
      <i class="bi bi-trash text-danger fs-4"></i>
    </a>
  `,
})
export class DeleteButtonComponent implements ICellRendererAngularComp {
  @Output() deleteClicked = new EventEmitter<number>(); // Emit ID of the row
  public params: any;

  agInit(params: ICellRendererParams): void {
    this.params = params;
  }

  onDelete() {
    const id = this.params.data.id; // Get ID of the row
    this.deleteClicked.emit(id); // Emit ID to parent component
  }

  refresh(params: any): boolean {
    return false;
  }
}
