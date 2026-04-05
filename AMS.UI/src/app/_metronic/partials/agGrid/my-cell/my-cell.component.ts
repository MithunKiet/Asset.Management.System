import { Component } from '@angular/core';
import { ICellRendererAngularComp } from 'ag-grid-angular';
import { ICellRendererParams } from 'ag-grid-community';

@Component({
  selector: 'app-my-cell',
  template: `<div class="form-check form-check-custom form-check-solid form-check-success form-switch">
            <input 
              type="checkbox" 
              class="form-check-input"
              style="margin: 10px;"
              [checked]="value"
              (change)="onChange($event)"
            />
          </div>`,
  styles: ``,
})
export class MyCellComponent implements ICellRendererAngularComp {
  onChange($event: Event) {
    console.log($event)
    alert('cell value :-' + this.value);
  }
  buttonText:string ='Default';
  public params: any;
  value: any;
  agInit(params: ICellRendererParams): void {
    this.value = params.value;
  }

  refresh(params: any): boolean {
    return false;
  }
}
