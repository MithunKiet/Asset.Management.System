import {
  ChangeDetectorRef,
  Component,
  EventEmitter,
  Output,
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { ICellRendererAngularComp } from 'ag-grid-angular';
import { ICellRendererParams } from 'ag-grid-community';
import { DecodedToken } from 'src/app/_metronic/layout/components/sidebar/sidebar-menu/sidebar-menu.component';
import { AuthService } from 'src/app/modules/auth';

//#region 🔸 Interface
interface CustomCellRendererParams extends ICellRendererParams {
  onEditModalOpen?: (data: any) => void;
  onAllocation?: (data: any) => void;
  onReturn?: (data: any) => void;
  onBarcode?: (data: any) => void;
  onItemDelete?: (data: any) => void;
  onHistoryClick?: (data: any) => void;
  onViewClick?: (data: any) => void;
  showEditButton?: boolean;
  showAllocateButton?: boolean;
  showReturnButton?: boolean;
  showBarcodeButton?: boolean;
  showDeleteButton?: boolean;
  showHistoryButton?: boolean;
  showViewButton?: boolean;
  onDepartmentMap?: (data: any) => void;
}
//#endregion

@Component({
  selector: 'app-action-buttons',
  standalone: true,
  imports: [CommonModule],
  styles: [
    `
      .btn.btn-icon {
        width: calc(0.5em + 0.8rem + 2px) !important;
      }
    `,
  ],
  template: `
    <a
      *ngIf="showEditButton"
      class="btn btn-icon cursor-pointer"
      (click)="handleClick('edit')"
      title="Edit"
    >
      <i class="bi bi-pencil-square text-primary fs-4"></i>
    </a>
    <a
      *ngIf="showAllocateButton"
      class="btn btn-icon cursor-pointer"
      (click)="handleClick('allocate')"
      title="Allocate"
    >
      <img
        style="height: 15px;"
        src="./assets/media/assets/asset-allocation.jpg"
        alt="Allocate"
      />
    </a>
    <a
      *ngIf="showReturnButton"
      class="btn btn-icon cursor-pointer"
      (click)="handleClick('return')"
      title="Return"
    >
      <i class="fa-regular fa-hand-lizard fs-4"></i>
    </a>
    <a
      *ngIf="showBarcodeButton"
      class="btn btn-icon cursor-pointer"
      (click)="handleClick('barcode')"
      title="Barcode"
    >
      <i class="fa-solid fa-barcode fs-4"></i>
    </a>
    <a
      *ngIf="showHistoryButton"
      class="btn btn-icon cursor-pointer"
      (click)="onHistoryClick()"
      title="History"
    >
      <i class="bi bi-clock-history text-info fs-4"></i>
    </a>
    <a
      *ngIf="showDeleteButton"
      class="btn btn-icon cursor-pointer"
      (click)="handleClick('delete')"
      title="Delete"
    >
      <i class="bi bi-trash text-danger fs-4"></i>
    </a>

    <a
      *ngIf="showViewButton"
      class="btn btn-icon cursor-pointer"
      (click)="handleClick('view')"
      title="View"
    >
      <i class="bi bi-eye text-primary fs-4"></i>
    </a>
    <a
    *ngIf="showDepartmentMapButton"
    class="btn btn-icon cursor-pointer"
    (click)="handleClick('departmentMap')"
    title="Department Map"
    >
  <i class="bi bi-diagram-3 text-warning fs-4"></i>
</a>

  `,
})
export class MultipleActionButtonComponent implements ICellRendererAngularComp {
  //#region 🔸 Output Events
  @Output() editTriggered = new EventEmitter<any>();
  @Output() allocateTriggered = new EventEmitter<any>();
  @Output() returnTriggered = new EventEmitter<any>();
  @Output() barcodeTriggered = new EventEmitter<any>();
  @Output() deleteTriggered = new EventEmitter<any>();
  @Output() historyTriggered = new EventEmitter<any>();
  @Output() viewTriggered = new EventEmitter<any>();
  //#endregion

  //#region 🔸 Component Properties
  params!: CustomCellRendererParams;
  decodedToken: DecodedToken | null = null;

  showEditButton = false;
  showAllocateButton = false;
  showReturnButton = false;
  showBarcodeButton = false;
  showDeleteButton = false;
  showHistoryButton = false;
  showViewButton = false;
  showDepartmentMapButton = false;
  //#endregion

  //#region 🔸 Constructor
  constructor(
    private _authService: AuthService,
    private cdr: ChangeDetectorRef
  ) { }
  //#endregion

  //#region 🔸 ag-Grid Lifecycle
  agInit(params: CustomCellRendererParams): void {
    this.params = params;
    const token = this._authService.getToken() || '';
    this.decodedToken = this._authService.getDecodecToken(token);
    this.setButtonVisibility();
    this.validateParams();
  }

  refresh(params: CustomCellRendererParams): boolean {
    this.params = params;
    this.setButtonVisibility();
    return true;
  }
  //#endregion

  //#region 🔸 UI Logic
  private setButtonVisibility(): void {
    const data = this.params.data;
    const allowedRoles = ['systemadministrator', 'systemadmin', 'superadmin', 'admin', 'blm'];
    const userRole = this.decodedToken?.roles;



    const isAllowedRole = this.decodedToken?.roles?.some(r => allowedRoles.includes(r.toLowerCase())) ?? false;

    this.showEditButton = !!this.params.onEditModalOpen && isAllowedRole;
    this.showAllocateButton = data && !data.isAssigned && !!this.params.onAllocation && isAllowedRole;
    this.showReturnButton = data && data.isAssigned && !!this.params.onReturn;
    this.showBarcodeButton = !!this.params.onBarcode;
    this.showDeleteButton = !!this.params.onItemDelete && isAllowedRole;
    this.showHistoryButton = !!this.params.onHistoryClick;
    this.showViewButton = !!this.params.onViewClick;
    this.showDepartmentMapButton = !!this.params.onDepartmentMap && isAllowedRole;
  }

  private validateParams(): void {
    const checks: { key: keyof CustomCellRendererParams; message: string }[] = [
      { key: 'onEditModalOpen', message: 'The edit handler is missing.' },
      { key: 'onAllocation', message: 'The allocation handler is missing.' },
      { key: 'onReturn', message: 'The return handler is missing.' },
      { key: 'onBarcode', message: 'The barcode handler is missing.' },
      { key: 'onItemDelete', message: 'The delete handler is missing.' },
    ];
  }
  //#endregion

  //#region 🔸 Click Handlers
  handleClick(
    action: 'edit' | 'allocate' | 'return' | 'barcode' | 'delete' | 'view' | 'departmentMap'
  ): void {
    const actionMap: Record<typeof action, keyof CustomCellRendererParams> = {
      edit: 'onEditModalOpen',
      allocate: 'onAllocation',
      return: 'onReturn',
      barcode: 'onBarcode',
      delete: 'onItemDelete',
      view: 'onViewClick',
      departmentMap: 'onDepartmentMap',
    };

    const handler = this.params[actionMap[action]];
    if (!this.params?.data || !handler) {
      console.error(
        `[MultipleActionButtonComponent]: ${action} action failed — data or handler is missing.`
      );
      return;
    }

    try {
      handler(this.params.data);
      if (action !== 'departmentMap') {
        this.emitEvent(action);
      }
    } catch (error) {
      console.error(
        `[MultipleActionButtonComponent]: Error while executing the ${action} handler.`,
        error
      );
    }
  }

  onHistoryClick(): void {
    if (!this.params.data || !this.params.onHistoryClick) {
      console.error(
        '[MultipleActionButtonComponent]: History action failed — data or handler is missing.'
      );
      return;
    }

    try {
      this.params.onHistoryClick(this.params.data);
      this.historyTriggered.emit(this.params.data);
    } catch (error) {
      console.error(
        '[MultipleActionButtonComponent]: Error while executing the history handler.',
        error
      );
    }
  }

  onViewClick(): void {
    if (!this.params.data || !this.params.onViewClick) {
      console.error(
        '[MultipleActionButtonComponent]: View action failed — data or handler is missing.'
      );
      return;
    }

    try {
      this.params.onViewClick(this.params.data);
      this.viewTriggered.emit(this.params.data);
    } catch (error) {
      console.error(
        '[MultipleActionButtonComponent]: Error while executing the View handler.',
        error
      );
    }
  }
  //#endregion

  //#region 🔸 Event Emitters
  private emitEvent(
    action: 'edit' | 'allocate' | 'return' | 'barcode' | 'delete' | 'view'
  ): void {
    const eventMap = {
      edit: this.editTriggered,
      allocate: this.allocateTriggered,
      return: this.returnTriggered,
      barcode: this.barcodeTriggered,
      delete: this.deleteTriggered,
      view: this.viewTriggered,

    };
    eventMap[action].emit(this.params.data);
  }
  //#endregion
}
