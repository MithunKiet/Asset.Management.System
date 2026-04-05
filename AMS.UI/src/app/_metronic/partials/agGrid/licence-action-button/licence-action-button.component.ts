import { Component, EventEmitter, Output } from '@angular/core';
import { ICellRendererAngularComp } from 'ag-grid-angular';
import { ICellRendererParams } from 'ag-grid-community';
import { CommonModule, DatePipe, JsonPipe } from '@angular/common';

interface CustomCellRendererParams extends ICellRendererParams {
    onEditModalOpen?: (data: any) => void;
    onAllocation?: (data: any) => void;
}


@Component({
    selector: 'app-action-buttons',
    standalone: true,
    imports: [CommonModule],
    styles: [`
        .btn.btn-icon {
            width: calc(0.5em + .8rem + 2px) !important;
        }
    `],
    template: `
    <a class="btn btn-icon cursor-pointer" (click)="handleClick('edit')" title="Edit">
      <i class="bi bi-pencil-square text-primary fs-4"></i>
    </a>
    <a class="btn btn-icon cursor-pointer" (click)="handleClick('allocate')" title="Allocate">
        <img style="height: 15px;" src="./assets/media/assets/asset-allocation.jpg" alt="Allocate">
    </a>
  `,
})

export class LicenceActionButtonComponent implements ICellRendererAngularComp {
    @Output() editTriggered = new EventEmitter<any>();
    @Output() allocateTriggered = new EventEmitter<any>();
    

    params!: CustomCellRendererParams;
    showAllocateButton = true;
    showDeleteButton = false;

    agInit(params: CustomCellRendererParams): void {
        this.params = params;
        this.validateParams();
    }

    private validateParams(): void {
        const warnings: { key: keyof CustomCellRendererParams; message: string }[] = [
            { key: 'onEditModalOpen', message: 'Edit action handler is missing.' },
            { key: 'onAllocation', message: 'Allocation action handler is missing.' },
           
        ];

        warnings.forEach(({ key, message }) => {
            if (!this.params[key]) {
                console.warn(`[LicenceActionButtonComponent]: ${message}`);
            }
        });
    }

    handleClick(action: 'edit' | 'allocate'): void {
        const actionMap: Record<typeof action, keyof CustomCellRendererParams> = {
            edit: 'onEditModalOpen',
            allocate: 'onAllocation',
         
        };

        const handler = this.params[actionMap[action]];
        if (!this.params?.data || !handler) {
            console.error(`[LicenceActionButtonComponent]: ${action} action failed - data or handler is missing.`);
            return;
        }

        try {
            handler(this.params.data);
            this.emitEvent(action);
        } catch (error) {
            console.error(`[LicenceActionButtonComponent]: Error executing ${action} action`, error);
        }
    }

    private emitEvent(action: 'edit' | 'allocate'): void {
        const eventMap = {
            edit: this.editTriggered,
            allocate: this.allocateTriggered
        };

        eventMap[action].emit(this.params.data);
    }

    refresh(params: CustomCellRendererParams): boolean {
        this.params = params;
        return true;
    }
}