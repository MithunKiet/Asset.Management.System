import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Output } from '@angular/core';
import { ICellRendererAngularComp } from 'ag-grid-angular';
import { ICellRendererParams } from 'ag-grid-community';

interface CustomCellRendererParams extends ICellRendererParams {
  onView?: (data: any) => void;
  btnText?: string;     // 👈 New: Button text
  btnClass?: string;    // 👈 New: Button class (example: 'btn btn-primary btn-sm')
}

@Component({
  selector: 'app-detail-button',
  standalone: true,
  imports: [CommonModule ],
  template: `
    <button
      type="button"
      class="detail-button"
      (click)="handleViewClick()"
      [style.fontSize.px]="10"      >
      {{ buttonText }}
    </button>
  `,
   styles: `
    .detail-button {
      font-size: 14px;
      line-height: 1.5;
      border-radius: 4px;
      border: 1px solid transparent;
      cursor: pointer;
      transition: all 0.3s ease;
      background-color: #007bff;
      color: white;
      display: inline-flex;
      align-items: center;
      justify-content: center;
    }

    .detail-button:hover {
      background-color: #0069d9;
      transform: translateY(-1px);
    }

    .detail-button:active {
      transform: translateY(0);
    }

    .detail-button:focus {
      outline: none;
      box-shadow: 0 0 0 3px rgba(0, 123, 255, 0.25);
    }
  `
})
export class DetailButtonComponent implements ICellRendererAngularComp {
  @Output() editTriggered = new EventEmitter<any>();
  @Output() deleteTriggered = new EventEmitter<any>();

  params!: CustomCellRendererParams;
  buttonText: string = 'Show';     // Default
  buttonClass: string = 'btn btn-primary btn-sm p-1'; // Default

  agInit(params: CustomCellRendererParams): void {
    this.params = params;

    this.buttonText = params.btnText || 'Show';    // 👈 Default to 'Show' if not provided
    this.buttonClass = params.btnClass || 'btn btn-primary btn-sm p-1';  // 👈 Default class

    if (!params.onView) {
      console.warn('[DetailButtonComponent]: Missing onView handler.');
    }
  }

  handleViewClick(): void {
    if (!this.params.data || !this.params.onView) {
      console.error('[DetailButtonComponent]: Edit action failed - missing data or handler.');
      return;
    }

    try {
      this.params.onView(this.params.data);
      this.editTriggered.emit(this.params.data);
    } catch (error) {
      console.error('[DetailButtonComponent]: Error executing onView handler.', error);
      alert('Failed to open edit modal.');
    }
  }

  refresh(params: CustomCellRendererParams): boolean {
    this.params = params;

    // Optional: Update dynamic values again
    this.buttonText = params.btnText || 'Show';
    this.buttonClass = params.btnClass || 'btn btn-primary btn-sm p-1';

    return true;
  }
}
