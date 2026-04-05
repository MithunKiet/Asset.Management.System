import { NgModule } from '@angular/core';
import { Routes, RouterModule } from '@angular/router';
import { AuthGuard } from './modules/auth/services/auth.guard';
export const routes: Routes = [
  {
    path: 'auth',
    loadChildren: () =>
      import('./modules/auth/auth.module').then((m) => m.AuthModule),
  },
  {
    path: 'error',
    loadChildren: () =>
      import('./modules/errors/errors.module').then((m) => m.ErrorsModule),
  },


  {
    path: 'allocated-summary',
    loadChildren: () =>
      import('./pages/assets/asset-allocation-summary/asset-allocation-summary.module').then(
        (m) => m.AssetAllocationSummaryModule
      ),
    data: { title: 'Allocation Summary' },
  },
  {
    path: 'asset-detail',
    loadChildren: () =>
      import('./pages/transaction/asset-detail/asset-detail.module').then(
        (m) => m.AssetDetailModule
      ),
    data: { title: 'Asset Detail' },
  },

  {
    path: 'it-consumables',
    loadChildren: () =>
      import('./pages/accessories/it-consumable-issue/it-consumable-issue.module').then(
        (m) => m.ItConsumableIssueModule
      ),
    data: { title: 'IT Consumable Issue' },
  },
  {
    path: 'allocated-asset-approval',
    loadChildren: () =>
      import('./pages/assets/asset-allocation-approval/asset-allocation-approval.module').then(
        (m) => m.AssetAllocationApprovalModule
      ),
    data: { title: 'Allocation Summary' },
  },
  {
    path: 'asset-info',
    loadChildren: () =>
      import('./pages/reports/it/asset-info/asset-info.module').then(
        (m) => m.AssetInfoModule
      ),
    data: { title: 'Asset Info' },
  },
  {
    path: 'purchaseOrder',
    loadChildren: () =>
      import('./pages/purchaseOrder/view-po/view-po.module').then(
        (m) => m.ViewPoModule
      ),
    data: { title: 'View Purchase Order' },
  },
  // ✅ REPORTS SHOULD BE PUBLIC
  {
    path: 'reports',
    children: [
      {
        path: 'logistics',
        loadChildren: () =>
          import('./routes/logistics/logistics-report.module')
            .then(m => m.LogisticsReportModule)
      },
      {
        path: 'it',
        loadChildren: () =>
          import('./routes/it/it-report.module')
            .then(m => m.ITReportModule)
      }
    ]
  },

  {
    path: '',
    canActivate: [AuthGuard],
    loadChildren: () =>
      import('./_metronic/layout/layout.module').then((m) => m.LayoutModule),
  },
  { path: '**', redirectTo: 'error/404' },
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule],
})
export class AppRoutingModule { }
