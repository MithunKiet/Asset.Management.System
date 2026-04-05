
import { ChangeDetectorRef, Component, ElementRef, OnInit, ViewChild } from '@angular/core';
import { MenuService } from 'src/app/services/menu/menu.service';
import Swal from 'sweetalert2';
import { Organization } from 'src/app/models/dto/organization/organization';
import { OrganizationService } from 'src/app/services/organization/organization.service';
import { OrganizationDepartment } from 'src/app/models/dto/organization/OrganizationDepartment';
import { RolesService } from 'src/app/services/roles/roles.service';
import { AppRole } from 'src/app/models/dto/roles/roles';
import { MenuMapping, RoleMenuMappingDto, RollSubMenuMapping } from 'src/app/models/dto/menu/menuMapping/menuMapping';
import { ToastrService } from 'ngx-toastr';

@Component({
  selector: 'app-menumapping',
  templateUrl: './menumapping.component.html',
  styleUrls: ['./menumapping.component.scss'] // ✅ Fixed incorrect  MenumappingComponent property name (`styleUrl` → `styleUrls`)
})

export class MenumappingComponent implements OnInit {
  // #region Properties
  activeMenus: { [key: string]: boolean } = {};
  selectedMenus: { [key: string]: boolean } = {};
  menuMapping: MenuMapping[] = [];
  organizations: Organization[] = [];
  organizationDepartments: OrganizationDepartment[] = [];
  appRole: AppRole[] = [];

  @ViewChild('ddlOrganization') ddlOrganization?: ElementRef;
  @ViewChild('ddlDepartment') ddlDepartment?: ElementRef;
  @ViewChild('ddlRole') ddlRole?: ElementRef;
  // #endregion

  // #region Constructor
  constructor(
    private menuService: MenuService,
    private orgService: OrganizationService,
    private cdr: ChangeDetectorRef,
    private roles: RolesService,
    private toastr: ToastrService
  ) {}
  // #endregion

  // #region Lifecycle Hooks
  ngOnInit(): void {
    this.getOrganizations();
    this.getAllRoles();
  }
  // #endregion

  // #region Menu Mapping Methods
  getRoleMenu(event: Event): void {
    const organizationId = Number(this.ddlOrganization?.nativeElement.value);
    const departmentId = Number(this.ddlDepartment?.nativeElement.value);
    const roleId = Number(this.ddlRole?.nativeElement.value);

    if (organizationId === 0 || departmentId === 0 || roleId === 0) {
      Swal.fire({
        icon: 'warning',
        title: 'Missing Selection',
        text: 'Please select Organization, Department, and Role before proceeding.',
        confirmButtonText: 'OK'
      });
      return;
    }

    this.getRoleMenuMappings(organizationId, departmentId, roleId);
  }

  getRoleMenuMappings(organizationId: number, departmentId: number, roleId: number = 0): void {
    this.menuService.fetchRoleMenuMappings(organizationId, departmentId, roleId).subscribe({
      next: (response) => {
        this.menuMapping = response.data.map((menu: MenuMapping) => {
          menu.roleId = roleId;
          menu.departmentId = departmentId;
          menu.organizationId = organizationId;
          menu.isParentMenu = true;

          menu.subMenus = menu.subMenus.map((sub: RollSubMenuMapping) => ({
            ...sub,
            roleId,
            departmentId,
            organizationId,
            isParentMenu: false
          }));

          return menu;
        });

        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching Menu:', err);
      }
    });
  }
  // #endregion

  // #region Organization Methods
  getOrganizations(): void {
    this.orgService.getOrganizations().subscribe({
      next: (response) => {
        this.organizations = response.data;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching organizations:', err);
      }
    });
  }

  onOrganizationChanged(event: Event): void {
    const selectedId = Number((event.target as HTMLSelectElement).value);
    this.getDepartmentsByOrganization(selectedId);
  }

  getDepartmentsByOrganization(organizationId: number): void {
    if (organizationId <= 0) return;
    this.organizationDepartments = [];
    this.orgService.fatchDepartmentsByOrganization(organizationId).subscribe({
      next: (response) => {
        if (response?.data) {
          this.organizationDepartments = response.data;
          this.cdr.detectChanges();
        } else {
          console.error('No departments found for organization ID:', organizationId);
        }
      },
      error: (err) => {
        console.error('Error fetching departments:', err);
      }
    });
  }
  // #endregion

  // #region Role Methods
  getAllRoles(): void {
    this.roles.fatchAllRole().subscribe({
      next: (response) => {
        this.appRole = response.data;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching roles:', err);
      }
    });
  }
  // #endregion

  // #region Save Menu Mapping
  async saveRoleMenu(): Promise<void> {
    const organizationId = Number(this.ddlOrganization?.nativeElement.value);
    const departmentId = Number(this.ddlDepartment?.nativeElement.value);
    const roleId = Number(this.ddlRole?.nativeElement.value);

    const selectedMappings: RoleMenuMappingDto[] = [];
    this.menuMapping.forEach(menu => {
      menu.subMenus?.forEach(sub => {
        if (sub.isActive) {
          selectedMappings.push({
            menuId: sub.id,
            isParentMenu: false,
            roleId,
            departmentId,
            organizationId,
            isActive: true
          });
        }
      });
    });

    if (selectedMappings.length === 0) {
      Swal.fire({
        icon: 'warning',
        title: 'No Menu Selected',
        text: 'Please select at least one menu or submenu before saving.',
        confirmButtonText: 'OK'
      });
      return;
    }

    const result = await Swal.fire({
      title: 'Confirm Action',
      text: 'Are you sure you want to update the menu mappings for this role?',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Yes, update',
      cancelButtonText: 'No, cancel'
    });

    if (result.isConfirmed) {
      const response = await this.menuService.saveRoleMenuMappings(selectedMappings);
      if (response.isSucceeded) {
        this.toastr.success(response.message, 'Success!');
      } else {
        this.toastr.error(response.message, 'Error!');
      }
    }
  }
  // #endregion

  // #region Checkbox Handlers
  onSelectAllChange(event: Event): void {
    const isChecked = (event.target as HTMLInputElement).checked;
    this.menuMapping.forEach(menu => {
      menu.isActive = isChecked;
      if (menu.subMenus) {
        menu.subMenus.forEach(sub => (sub.isActive = isChecked));
      }
    });
    console.log('Select All Changed:', isChecked);
  }
  // #endregion

}





