import { Component, EventEmitter, Output } from '@angular/core';
import { ICellRendererAngularComp } from 'ag-grid-angular';
import { ICellRendererParams } from 'ag-grid-community';

// Extended interface for AG Grid cell params
interface CustomCellRendererParams extends ICellRendererParams {
  onView?: (data: any) => void;
}

@Component({
  selector: 'app-eye-button',
  standalone: true,
  imports: [],
  template: `
   <a class="btn btn-icon cursor-pointer" (click)="handleViewClick()">
      <i class="bi bi-eye text-info fs-4"></i>
   </a>

  `,
  styles: ``
})
export class EyeButtonComponent implements ICellRendererAngularComp {
  @Output() editTriggered = new EventEmitter<any>();
  @Output() deleteTriggered = new EventEmitter<any>(); // Not used but available

  params!: CustomCellRendererParams;

  agInit(params: CustomCellRendererParams): void {
    this.params = params;

    if (!params.onView) {
      console.warn('[EyeButtonComponent]: Missing onView handler.');
    }
  }

  handleViewClick(): void {
    if (!this.params.data || !this.params.onView) {
      console.error('[EyeButtonComponent]: Edit action failed - missing data or handler.');
      return;
    }

    try {
      this.params.onView(this.params.data);
      this.editTriggered.emit(this.params.data);
    } catch (error) {
      console.error('[EyeButtonComponent]: Error executing onView handler.', error);
      alert('Failed to open edit modal.');
    }
  }

  refresh(params: CustomCellRendererParams): boolean {
    this.params = params;
    return true;
  }
}
