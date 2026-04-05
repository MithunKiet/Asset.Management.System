import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { RoleGuard } from 'src/app/modules/auth/guards/role.guard';
import { AuthGuard } from 'src/app/modules/auth/services/auth.guard';

const routes: Routes = [
  // ============================
  // 🔓 PUBLIC ROUTE
  // ============================
  {
    path: 'asset-info',
    loadChildren: () =>
      import('../../pages/reports/it/asset-info/asset-info.module')
        .then(m => m.AssetInfoModule)
  },

  // ============================
  // 🔐 PRIVATE ROUTE
  // ============================
  {
    path: 'asset-detail',
    canActivate: [AuthGuard],
    canMatch: [RoleGuard],
    data: {
      roles: ['systemadministrator', 'superadmin', 'admin']
    },
    loadChildren: () =>
      import('../../pages/reports/it/asset-detail/asset-detail.module')
        .then(m => m.AssetDetailModule)
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class ITReportRoutingModule { }