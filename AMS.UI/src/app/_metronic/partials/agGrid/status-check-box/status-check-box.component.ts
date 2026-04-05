import { Component, EventEmitter, Output, ViewChild, ElementRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ICellRendererAngularComp } from 'ag-grid-angular';
import { ICellRendererParams } from 'ag-grid-community';
interface CustomCellRendererParams extends ICellRendererParams {
  onStatusToggle?: (id: number) => Promise<void>; // Function to toggle status
  marginStyle?: string; // Optional parameter for margin styling
  size?: 'xs' | 'sm' | 'lg'; // ✅ Dynamic size parameter
}

@Component({
  standalone: true,
  imports: [CommonModule],
  selector: 'app-status-check-box',
  template: `
    <div class="form-check form-check-custom form-check-success form-switch" 
         [ngClass]="sizeClass">
      <input 
        type="checkbox" 
        class="form-check-input"
        [style.margin]="marginStyle"
        [checked]="checked"
        (change)="toggleStatus($event)"
      />
    </div>
  `,
})
export class StatusCheckBoxComponent implements ICellRendererAngularComp {
  ///@Output() statusChanged = new EventEmitter<number>();
  @ViewChild('statusCheckbox') checkboxRef!: ElementRef<HTMLInputElement>;
  @Output() statusChanged = new EventEmitter<{ id: number, checkbox: HTMLInputElement }>();

  params!: CustomCellRendererParams;
  checked!: boolean;
  onStatusToggle?: (id: number) => Promise<void>;
  marginStyle: string = '10px';
  sizeClass: string = 'form-switch-sm'; // ✅ Default to 'sm'

  agInit(params: CustomCellRendererParams): void {
    this.params = params;
    this.checked = params.value;
    this.onStatusToggle = params.onStatusToggle ?? (() => Promise.reject('onStatusToggle function missing'));

    // Set margin dynamically
    this.marginStyle = params.marginStyle ?? '10px';

    // ✅ Apply size dynamically, default to 'sm'
    this.sizeClass = params.size ? `form-switch-${params.size}` : 'form-switch-sm';

    if (!params.onStatusToggle) {
      console.warn(`[StatusCheckBoxComponent]: Missing onStatusToggle function.`);
    }
  }

  async toggleStatus(event: Event) {
    const checkbox = event.target as HTMLInputElement;
    const id = this.params.data?.id;
    if (!id || !this.onStatusToggle) return;

    const previousChecked = this.checked;
    this.checked = checkbox.checked;

    try {
      await this.onStatusToggle(id);
      this.statusChanged.emit(id);
    } catch (error) {
      console.error(`[StatusCheckBoxComponent]: Failed to toggle status for ID ${id}`, error);
      this.checked = previousChecked;
      checkbox.checked = previousChecked;
      alert('Failed to update status.');
    }
  }

  refresh(params: CustomCellRendererParams): boolean {
    this.checked = params.value;
    this.marginStyle = params.marginStyle ?? '10px';
    this.sizeClass = params.size ? `form-switch-${params.size}` : 'form-switch-sm'; // ✅ Refresh size class dynamically, default to 'sm'
    return true;
  }
}
