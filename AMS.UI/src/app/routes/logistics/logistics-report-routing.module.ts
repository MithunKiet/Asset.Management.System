import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { RoleGuard } from 'src/app/modules/auth/guards/role.guard';
import { AuthGuard } from 'src/app/modules/auth/services/auth.guard';

const routes: Routes = [
    {
        path: '',
        canActivate: [AuthGuard],   // Protect whole module
        children: [
            {
                path: 'amortization',
                loadChildren: () =>
                    import('../../pages/reports/logistics/amortization-report/amortization-report.module')
                        .then(m => m.AmortizationReportModule),

                canMatch: [RoleGuard],
                data: {
                    title: 'Amortization Report',
                    roles: ['systemadministrator', 'superadmin', 'admin', 'protecteduser', 'blm']
                }
            },
            {
                path: 'repair-maintenance',
                loadChildren: () =>
                    import('../../pages/reports/logistics/repair-maintenance-report/repair-maintenance-report.module')
                        .then(m => m.RepairMaintenanceReportModule),

                canMatch: [RoleGuard],
                data: {
                    title: 'Repair Maintenance Report',
                    roles: ['systemadministrator', 'superadmin', 'admin', 'protecteduser', 'blm']
                }
            },
            {
                path: 'transfer-report',
                loadChildren: () =>
                    import('../../pages/reports/logistics/transfer-report/transfer-report.module')
                        .then(m => m.TransferReportModule),

                canMatch: [RoleGuard],
                data: {
                    title: 'Transfer Report',
                    roles: ['systemadministrator', 'superadmin', 'admin', 'protecteduser', 'blm']
                }
            },
            {
                path: 'disposal-report',
                loadChildren: () =>
                    import('../../pages/reports/logistics/disposal-report/disposal-report.module')
                        .then(m => m.DisposalReportModule),

                canMatch: [RoleGuard],
                data: {
                    title: 'Disposal Report',
                    roles: ['systemadministrator', 'superadmin', 'admin', 'protecteduser', 'blm']
                }
            }
        ]
    }
];

@NgModule({
    imports: [RouterModule.forChild(routes)],
    exports: [RouterModule]
})
export class LogisticsReportRoutingModule { }
