import { Component } from '@angular/core';

@Component({
  selector: 'checkbox-renderer',
  template: `
    <input
      type="checkbox"
      [checked]="params.value"
      (change)="onChange($event)"
    />
  `,
})
export class CheckboxRenderer {
  params: any;

  agInit(params: any): void {
    this.params = params;
  }

  onChange(event: any) {
    const checked = event.target.checked;
    this.params.node.setDataValue(this.params.colDef.field, checked);
  }
}
