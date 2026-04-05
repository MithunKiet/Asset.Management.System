import { Component, EventEmitter, Output } from '@angular/core';
import { ICellRendererAngularComp } from 'ag-grid-angular';
import { ICellRendererParams } from 'ag-grid-community';

@Component({
  selector: 'app-edit-button',
  standalone: true,
  imports: [],
  template: ` <a class="btn btn-icon cursor-pointer" (click)="onEdit()">
  <i class="bi bi-pencil-square text-info fs-4"></i>
</a>`,
  styles: ``
})
export class EditButtonComponent implements ICellRendererAngularComp {
  @Output() editClicked = new EventEmitter<any>(); // Emit row data on click
  public params: any;

  agInit(params: ICellRendererParams): void {
    this.params = params;
  }

  onEdit() {
    this.editClicked.emit(this.params.data); // Send row data to parent component
  }

  refresh(params: any): boolean {
    return false;
  }
}
