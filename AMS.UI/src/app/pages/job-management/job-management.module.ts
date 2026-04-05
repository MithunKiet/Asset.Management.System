import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { JobManagementRoutingModule } from './job-management-routing.module';
import { JobManagementComponent } from './job-management.component';

@NgModule({
  declarations: [
    JobManagementComponent
  ],
  imports: [
    CommonModule,
    JobManagementRoutingModule,
    FormsModule,
    ReactiveFormsModule,
  ]
})
export class JobManagementModule { }
// trigger recheck
