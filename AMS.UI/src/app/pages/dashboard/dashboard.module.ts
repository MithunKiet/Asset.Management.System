import { NgModule } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { DashboardComponent } from '../dashboard/dashboard.component';
import { RouterModule } from '@angular/router';
import { ModalsModule, WidgetsModule } from 'src/app/_metronic/partials';
import { HodDashboardComponent } from "./role-partials/hod-dashboard/hod-dashboard.component";
import { SuperAdminDashboardComponent } from "./role-partials/super-admin-dashboard/super-admin-dashboard.component";
import { ViewerDashboardComponent } from "./role-partials/viewer-dashboard/viewer-dashboard.component";
import { LogisticAdminDashboardComponent } from "./role-partials/logistic-admin-dashboard/logistic-admin-dashboard.component";
import { BlmDashboardComponent } from "./role-partials/blm-dashboard/blm-dashboard.component";
import { ActiveUsersWidgetComponent } from "../widgets/active-users-widget/active-users-widget.component";
import { ActiveUsersListComponent } from "../widgets/active-users-list/active-users-list.component";
import { MAT_DATE_LOCALE } from '@angular/material/core';



@NgModule({
    declarations: [DashboardComponent],
    imports: [
        CommonModule,
        RouterModule.forChild([
            {
                path: '',
                component: DashboardComponent,
            },
        ]),
        WidgetsModule,
        ModalsModule,
        HodDashboardComponent,
        SuperAdminDashboardComponent,
        ViewerDashboardComponent,
        LogisticAdminDashboardComponent,
        BlmDashboardComponent,
        ActiveUsersWidgetComponent,
        ActiveUsersListComponent
    ],
    providers: [
        DatePipe,
        { provide: MAT_DATE_LOCALE, useValue: 'en-GB' }, // ✅ Set default date format to DD/MM/YYYY

    ]
})
export class DashboardModule { }
