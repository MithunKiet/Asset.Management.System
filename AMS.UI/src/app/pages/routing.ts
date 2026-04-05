import { Routes } from '@angular/router';
import { AuthGuard } from '../modules/auth/services/auth.guard';
import { RoleGuard } from '../modules/auth/guards/role.guard';
import { ForbiddenComponent } from '../modules/forbidden/forbidden.component';



const Routing: Routes = [

  {
    path: 'dashboard',
    canActivate: [AuthGuard],
    loadChildren: () => import('./dashboard/dashboard.module').then(m => m.DashboardModule),
    data: { title: 'Dashboard', roles: ['admin', 'user'] }, // Role-based access
  },
  {
    path: 'dashboard1',
    canActivate: [AuthGuard],
    loadChildren: () => import('./masters/dashboard/dashboard.module').then(m => m.DashboardModule),
    data: { title: 'Dashboard', roles: ['admin', 'user'] }, // Role-based access
  },
  {
    path: 'job-management',
    canActivate: [AuthGuard],
    loadChildren: () => import('./job-management/job-management.module').then(m => m.JobManagementModule),
    data: { title: 'Job Management', roles: ['systemadministrator'] },
  },
  {
    path: 'masters',
    canActivate: [AuthGuard],  // Apply guard once for all nested routes
    children: [
      {
        path: 'aggrid',
        loadChildren: () => import('./angular-grid/angular-grid.module').then(m => m.AngularGridModule),
        data: { title: 'AG-Grid', roles: ['systemadministrator', 'superadmin', 'admin'] }
      },
      {
        path: 'user', loadChildren: () => import('./masters/users/users.module').then(m => m.UsersModule),
        canMatch: [RoleGuard],
        data: { title: 'Users', roles: ['systemadministrator', 'superadmin', 'admin', 'protecteduser'] }
      },
      {
        path: 'vendor', loadChildren: () => import('./masters/vendor/vendor.module').then(m => m.VendorModule),
        canMatch: [RoleGuard],
        data: { title: 'Branch', roles: ['systemadministrator', 'superadmin', 'admin'] }
      },
      {
        path: 'branch', loadChildren: () => import('./masters/branch/branch.module').then(m => m.BranchModule),
        canMatch: [RoleGuard],
        data: { title: 'Branch', roles: ['systemadministrator', 'superadmin', 'admin'] }
      },
      {
        path: 'brand', loadChildren: () => import('./masters/brand/brand.module').then(m => m.BrandModule),
        canMatch: [RoleGuard],
        data: { title: 'Brand', roles: ['systemadministrator', 'superadmin', 'admin'] }
      },
      {
        path: 'category', loadChildren: () => import('./masters/category/category.module').then(m => m.CategoryModule),
        canMatch: [RoleGuard],
        data: { title: 'Category', roles: ['systemadministrator', 'superadmin', 'admin'] }
      },
      {
        path: 'department', loadChildren: () => import('./masters/department/department.module').then(m => m.DepartmentModule),
        canMatch: [RoleGuard],
        data: { title: 'Department', roles: ['systemadministrator', 'superadmin', 'admin'] }
      },
      {
        path: 'designation', loadChildren: () => import('./masters/designation/designation.module').then(m => m.DesignationModule),
        canMatch: [RoleGuard],
        data: { title: 'Designation', roles: ['systemadministrator', 'superadmin', 'admin'] }
      },
      {
        path: 'organization', loadChildren: () => import('./masters/organization/organization.module').then(m => m.OrganizationModule),
        canMatch: [RoleGuard],
        data: { title: 'Organization', roles: ['systemadministrator'] }
      },
      {
        path: 'region', loadChildren: () => import('./masters/region/region.module').then(m => m.RegionModule),
        canMatch: [RoleGuard],
        data: { title: 'Region', roles: ['systemadministrator', 'superadmin', 'admin'] }
      },
      {
        path: 'state', loadChildren: () => import('./masters/state/state.module').then(m => m.StateModule),
        canMatch: [RoleGuard],
        data: { title: 'State', roles: ['systemadministrator', 'superadmin', 'admin'] }
      },
      {
        path: 'assets', loadChildren: () => import('./masters/asset/asset.module').then(m => m.AssetModule),
        canMatch: [RoleGuard],
        data: { title: 'Assets', roles: ['systemadministrator', 'superadmin', 'admin'] }
      },
      {
        path: 'model', loadChildren: () => import('./masters/model/model.module').then(m => m.ModelModule),
        canMatch: [RoleGuard],
        data: { title: 'Model', roles: ['systemadministrator', 'superadmin', 'admin'] }
      },
      {
        path: 'location', loadChildren: () => import('./masters/location/location.module').then(m => m.LocationModule),
        canMatch: [RoleGuard],
        data: { title: 'Location', roles: ['systemadministrator', 'superadmin', 'admin'] }
      },
      {
        path: 'menumapping', loadChildren: () => import('./masters/menumapping/menumapping.module').then(m => m.MenumappingModule),
        canMatch: [RoleGuard],
        data: { title: 'Menumapping', roles: ['systemadministrator'] }
      },

      {
        path: 'warehouse', loadChildren: () => import('./masters/warehouse/warehouse.module').then(m => m.WarehouseModule),
        canMatch: [RoleGuard],
        data: { title: 'Warehouse', roles: ['systemadministrator', 'superadmin', 'admin'] }
      },
      {
        path: 'problem-master', loadChildren: () => import('./masters/problem-master/problem-master.module').then(m => m.ProblemMasterModule),
        canMatch: [RoleGuard],
        data: { title: 'Problem Master', roles: ['systemadministrator', 'superadmin', 'admin'] }
      },
      {
        path: 'warehouse-infrastructure', loadChildren: () => import('./logistics/warehouse-infrastructure/warehouse-infrastructure.module').then(m => m.WarehouseInfrastructureModule),
        canMatch: [RoleGuard],
        data: { title: 'Warehouse Infrastructure', roles: ['systemadministrator', 'superadmin', 'admin'] }
      },
    ],
  },
  {
    path: 'approvals',
    canActivate: [AuthGuard],
    children: [
      {
        path: 'assets',
        loadChildren: () =>
          import('./approvals/asset-inventory-verification/asset-inventory-verification.module')
            .then(m => m.AssetInventoryVerificationModule),
        canMatch: [RoleGuard],
        data: { title: 'Asset Inventory Verification', roles: ['systemadministrator', 'superadmin', 'admin', 'protecteduser', 'blm', 'bm', 'bcm'] }
      },
      {
        path: 'asset-verification',
        loadChildren: () =>
          import('./approvals/asset-verification/asset-verification.module')
            .then(m => m.AssetVerificationModule),
        canMatch: [RoleGuard],
        data: { title: 'Monthly Asset Verification', roles: ['systemadministrator', 'superadmin', 'admin', 'bm', 'bcm'] }
      },

    ]
  },

  {
    path: 'assets',
    canActivate: [AuthGuard],  // Apply guard once for all nested routes
    children: [
      {
        path: 'procurement', loadChildren: () => import('./assets/asset-procurement/asset-procurement.module').then(m => m.AssetProcurementModule),
        canMatch: [RoleGuard],
        data: { title: 'IT Asset', roles: ['systemadministrator', 'superadmin', 'admin', 'protecteduser', 'blm'] }
      },
      {
        path: 'manageasset', loadChildren: () => import('./assets/manage-assets/manage-assets.module').then(m => m.ManageAssetsModule),
        canMatch: [RoleGuard],
        data: { title: 'IT Asset', roles: ['systemadministrator', 'superadmin', 'admin', 'protecteduser', 'blm'] }
      },
      {
        path: 'asset-configuration', loadChildren: () => import('./assets/asset-configuration/asset-configuration.module').then(m => m.AssetConfigurationModule),
        canMatch: [RoleGuard],
        data: { title: 'Asset-Config', roles: ['systemadministrator', 'superadmin', 'admin', 'protecteduser'] }
      },
      {
        path: 'managelogisticsasset', loadChildren: () => import('./assets/manage-logistics-asset/manage-logistics-asset.module').then(m => m.ManageLogisticsAssetModule),
        canMatch: [RoleGuard],
        data: { title: 'Logistics Asset', roles: ['systemadministrator', 'superadmin', 'admin', 'protecteduser'] }
      },
      {
        path: 'allocated-asstes', loadChildren: () => import('./assets/allocated-assets/allocated-assets.module').then(m => m.AllocatedAsstesModule),
        canMatch: [RoleGuard],
        data: { title: 'Allocated Assets', roles: ['systemadministrator', 'departmenthead', 'superadmin', 'admin'] }
      },
      {
        path: 'manage-datacards', loadChildren: () => import('./assets/manage-datacards/manage-datacards.module').then(m => m.ManageDatacardsModule),
        canMatch: [RoleGuard],
        data: { title: 'Data Card', roles: ['systemadministrator', 'superadmin', 'admin', 'protecteduser'] }
      },
      {
        path: 'asset-qr-code', loadChildren: () => import('./assets/asset-qr-code/asset-qr-code.module').then(m => m.AssetQrCodeModule),
        canMatch: [RoleGuard],
        data: { title: 'Asset QR Code', roles: ['systemadministrator', 'superadmin', 'admin', 'protecteduser'] }
      },
      {
        path: 'internal-purchase-request', loadChildren: () => import('./assets/internal.purchase.request/internal.purchase.request.module').then(m => m.InternalPurchaseRequestModule),

        data: {
          title: 'Internal Purchase Request',

        }
      }
    ],
  },
  {
    path: 'accessories',
    canActivate: [AuthGuard],  // Apply guard once for all nested routes
    children: [
      {
        path: 'accessory', loadChildren: () => import('./accessories/accessory/accessory.module').then(m => m.AccessoryModule),
        canMatch: [RoleGuard], data: { title: 'Accessory Inventory', roles: ['systemadministrator', 'superadmin', 'admin'] }
      },
      {
        path: 'inventory', loadChildren: () => import('./accessories/accessory-inventory/accessory-inventory.module').then(m => m.AccessoryInventoryModule),
        canMatch: [RoleGuard],
        data: { title: 'Accessory Inventory', roles: ['systemadministrator', 'superadmin', 'admin', 'protecteduser'] }
      },
      {
        path: 'allocation', loadChildren: () => import('./transaction/accessory-allocation/accessory-allocation.module').then(m => m.AccessoryAllocationModule),
        canMatch: [RoleGuard],
        data: { title: 'Accessory Allocation', roles: ['systemadministrator', 'superadmin', 'admin'] }
      },
      {
        path: 'allocation-details', loadChildren: () => import('./accessories/accessories-allocation-details/accessories-allocation-details.module').then(m => m.AccessoriesAllocationDetailsModule),
        canMatch: [RoleGuard],
        data: { title: 'Accessory Allocation Details', roles: ['systemadministrator', 'superadmin', 'admin'] }
      },

    ],
  },
  {
    path: 'transaction',
    canActivate: [AuthGuard],  // Apply guard once for all nested routes
    children: [
      {
        path: 'assetallocation', loadChildren: () => import('./transaction/asset-allocation/asset-allocation.module').then(m => m.AssetAllocationModule),
        canMatch: [RoleGuard],
        data: { title: 'Allocate Asset', roles: ['systemadministrator', 'superadmin', 'admin'] }
      },
      {
        path: 'allocation', loadChildren: () => import('./transaction/accessory-allocation/accessory-allocation.module').then(m => m.AccessoryAllocationModule),
        canMatch: [RoleGuard],
        data: { title: 'Accessory Allocation', roles: ['systemadministrator', 'superadmin', 'admin'] }
      },
      {
        path: 'assetreturn', loadChildren: () => import('./transaction/asset-return/asset-return.module').then(m => m.AssetReturnModule),
        canMatch: [RoleGuard],
        data: { title: 'Asset Return', roles: ['systemadministrator', 'superadmin', 'admin'] }
      },
      {
        path: 'transfer', loadChildren: () => import('./transaction/bulk-transfer/bulk-transfer.module').then(m => m.BulkTransferModule),
        canMatch: [RoleGuard],
        data: { title: 'Asset transfer', roles: ['systemadministrator', 'superadmin', 'admin'] }
      },
      {
        path: 'raise-request', loadChildren: () => import('./transaction/raise-request/raise-request.module').then(m => m.RaiseRequestModule),
        canMatch: [RoleGuard],
        data: { title: 'Raise Request', roles: ['systemadministrator', 'superadmin', 'admin', 'departmenthead', 'protecteduser', 'viewer', 'basicuser', 'blm', 'rlm'] }
      },
      {
        path: 'view-request', loadChildren: () => import('./transaction/view-raise-request/view-raise-request.module').then(m => m.ViewRaiseRequestModule),
        canMatch: [RoleGuard],
        data: { title: 'View Raise Request', roles: ['systemadministrator', 'superadmin', 'admin', 'departmenthead', 'protecteduser', 'viewer', 'basicuser', 'blm', 'rlm'] }
      },
      {
        path: 'view-acknowledgement', loadChildren: () => import('./transaction/view-requests/view-requests.module').then(m => m.ViewRequestsModule),
        canMatch: [RoleGuard],
        data: { title: 'View Request', roles: ['systemadministrator', 'superadmin', 'admin', 'departmenthead', 'protecteduser', 'viewer', 'basicuser', 'blm', 'rlm'] }
      },
      {
        path: 'data-card-allocation', loadChildren: () => import('./transaction/datacard-allocation/datacard-allocation.module').then(m => m.DatacardAllocationModule),
        canMatch: [RoleGuard],
        data: { title: 'Allocate Datacard', roles: ['systemadministrator', 'superadmin', 'admin', 'departmenthead', 'protecteduser', 'viewer', 'basicuser'] }
      },
    ],
  },
  {
    path: 'license',
    canActivate: [AuthGuard],  // Apply guard once for all nested routes
    children: [
      {
        path: 'inventory', loadChildren: () => import('./software/inventory/software-inventory/software-inventory.module').then(m => m.SoftwareInventoryModule),
        data: { title: 'Software Inventory', roles: ['systemadministrator', 'superadmin', 'admin'] }
      },
      {
        path: 'licenseallocation', loadChildren: () => import('./software/licenseallocation/license-allocation/license-allocation.module').then(m => m.LicenseAllocationModule),
        data: { title: 'Licence Allocation', roles: ['systemadministrator', 'superadmin', 'admin'] }
      },
      {
        path: 'viewLicense', loadChildren: () => import('./software/viewLicense/view-license/view-license.module').then(m => m.ViewLicenseModule),
        data: { title: 'View License ', roles: ['systemadministrator', 'superadmin', 'admin'] }
      },
    ],
  },
  {
    path: 'logistics',
    canActivate: [AuthGuard],  // Apply guard once for all nested routes
    children: [
      {
        path: 'warehouse', loadChildren: () => import('./masters/warehouse/warehouse.module').then(m => m.WarehouseModule),
        data: { title: 'Software Inventory', roles: ['systemadministrator', 'superadmin', 'admin'] }
      },
      {
        path: 'transaction', loadChildren: () => import('./logistics/blm/transactions/transactions.module').then(m => m.TransactionsModule),
        canMatch: [RoleGuard],
        data: { title: 'Transaction', roles: ['systemadministrator', 'superadmin', 'admin', 'protecteduser', 'blm'] }
      },
      {
        path: 'requests', loadChildren: () => import('./logistics/blm/requests/request-details.module').then(m => m.RequestDetailsModule),
        canMatch: [RoleGuard],
        data: { title: 'Transaction', roles: ['systemadministrator', 'superadmin', 'admin', 'protecteduser', 'blm'] }
      },
      {
        path: 'view/transaction', loadChildren: () => import('./logistics/admin/view-transaction.module').then(m => m.ViewTransactionModule),
        canMatch: [RoleGuard],
        data: { title: 'Transaction', roles: ['systemadministrator', 'superadmin', 'admin', 'protecteduser', 'blm'] }
      },
      {
        path: 'asset-disposal', loadChildren: () => import('./logistics/asset-dispose/asset-dispose.module').then(m => m.AssetDisposeModule),
        canMatch: [RoleGuard],
        data: { title: 'Asset Disposal', roles: ['systemadministrator', 'superadmin', 'admin', 'protecteduser', 'blm'] }
      },
      {
        path: 'asset-amortization', loadChildren: () => import('./logistics/asset-amortization/asset-amortization.module').then(m => m.AssetAmortizationModule),
        canMatch: [RoleGuard],
        data: { title: 'Asset amortization', roles: ['systemadministrator', 'superadmin', 'admin', 'protecteduser', 'blm'] }
      }
    ]

  },
  {
    path: 'purchaseOrder',
    canActivate: [AuthGuard],  // Apply guard once for all nested routes
    children: [
      {
        path: 'create-po', loadChildren: () => import('./purchaseOrder/create-po/create-po.module').then(m => m.CreatePoModule),
        canMatch: [RoleGuard],
        data: { title: 'Create PO', roles: ['systemadministrator', 'superadmin', 'admin'] }
      },
    ],
  },

  {
    path: 'gatePass',
    canActivate: [AuthGuard],  // Apply guard once for all nested routes
    children: [
      {
        path: 'Gate-pass', loadChildren: () => import('./gatePass/gate-pass/gate-pass.module').then(m => m.GatePassModule),
        canMatch: [RoleGuard],
        data: { title: 'Create Gate Pass', roles: ['systemadministrator', 'superadmin', 'admin', 'protecteduser',] }
      },
      {
        path: 'view-gate-pass', loadChildren: () => import('./gatePass/view-gate-pass/view-gate-pass.module').then(m => m.ViewGatePassModule),
        canMatch: [RoleGuard],
        data: { title: 'View Gate Pass', roles: ['systemadministrator', 'superadmin', 'departmenthead', 'admin', 'protecteduser', 'viewer'] }
      },
    ],
  },




  {
    path: '',
    redirectTo: '/dashboard',
    pathMatch: 'full',
  },
  {
    path: '**',
    redirectTo: 'error/404',
  },
  { path: 'forbidden', component: ForbiddenComponent },

];

export { Routing };
