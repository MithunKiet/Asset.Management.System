import { Component, EventEmitter, Output } from '@angular/core';
import { ICellRendererAngularComp } from 'ag-grid-angular';
import { ICellRendererParams } from 'ag-grid-community';
import { CommonModule, DatePipe, JsonPipe } from '@angular/common';


interface CustomCellRendererParams extends ICellRendererParams {
    onViewModalOpen?: (data: any) => void;
    onReturn?: (data: any) => void;
}

@Component({
    selector: 'app-return-buttons',
    standalone: true,
    imports: [CommonModule],
    styles: [`
        .btn.btn-icon {
            width: calc(0.5em + .8rem + 2px) !important;
        }
      `],
    template: `
         <a class="btn btn-icon cursor-pointer" (click)="handleClick('viewModal')" title="ViewModal">
         <i class="bi bi-pencil-square text-primary fs-4"></i>
         </a>
         
         <a *ngIf="showAllocateButton"  class="btn btn-icon cursor-pointer" (click)="handleClick('return')" title="Return">
         <i class="fa-regular fa-hand-lizard fs-4"></i>
         </a>`
    ,
})
export class LicenceReturnActionButtonComponent implements ICellRendererAngularComp {
    @Output() viewModalTriggered = new EventEmitter<any>();
    @Output() returnTriggered = new EventEmitter<any>();
    

    params!: CustomCellRendererParams;
    showAllocateButton = true;
    

    agInit(params: CustomCellRendererParams): void {
        this.params = params;
        //this.showAllocateButton = !!params.data?.isAssigned;
        //this.showDeleteButton = !!params.onItemDelete;

        this.showAllocateButton = params.data?.returnDone === 0 && params.data?.isReturn === 0;

        this.validateParams();
    }

    private validateParams(): void {
        const warnings: { key: keyof CustomCellRendererParams; message: string }[] = [
            { key: 'onViewModalOpen', message: 'Edit action handler is missing.' },
            { key: 'onReturn', message: 'Allocation action handler is missing.' }
           
        ];

        warnings.forEach(({ key, message }) => {
            if (!this.params[key]) {
                console.warn(`[LicenceReturnActionButtonComponent]: ${message}`);
            }
        });
    }

    handleClick(action: 'viewModal' | 'return' ): void {
        const actionMap: Record<typeof action, keyof CustomCellRendererParams> = {
            viewModal: 'onViewModalOpen',
            return: 'onReturn',
        };

        const handler = this.params[actionMap[action]];
        if (!this.params?.data || !handler) {
            console.error(`[LicenceReturnActionButtonComponent]: ${action} action failed - data or handler is missing.`);
            return;
        }

        try {
            handler(this.params.data);
            this.emitEvent(action);
        } catch (error) {
            console.error(`[LicenceReturnActionButtonComponent]: Error executing ${action} action`, error);
        }
    }

    private emitEvent(action: 'viewModal' | 'return' ): void {
        const eventMap = {
            viewModal: this.viewModalTriggered,
            return: this.returnTriggered,
        };

        eventMap[action].emit(this.params.data);
    }


    refresh(params: CustomCellRendererParams): boolean {
        this.params = params;
        return true;
    }
  

}