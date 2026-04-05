import { Component, ChangeDetectorRef, ViewChild } from '@angular/core';
import { ModalComponent, ModalConfig } from 'src/app/_metronic/partials';
import { Organization } from 'src/app/models/dto/organization/organization';
import { OrganizationDto } from 'src/app/models/dto/organization/organizationDto';
import { OrganizationService } from 'src/app/services/organization/organization.service';
import { ToastrService } from 'ngx-toastr';
import Swal from 'sweetalert2';


@Component({
  selector: 'app-organization',
  templateUrl: './organization.component.html',
  styleUrl: './organization.component.scss'
})
export class OrganizationComponent {
  // Properties
  newOrganization: OrganizationDto = new OrganizationDto();
  organizations: Organization[] = [];
  isLoading = true;
  isDismmissed = true;

  // ViewChild References
  @ViewChild('modalOrganization') private modalOrganization: ModalComponent | undefined;
  @ViewChild('modalUpdateOrganization') private modalUpdateOrganization: ModalComponent | undefined;
  @ViewChild('modalRegion') private modalRegion: ModalComponent | undefined;

  // Modal Configurations
  organizationModalConfig: ModalConfig = {
    modalTitle: 'Create Organization',
    dismissButtonLabel: 'Add Organization',
    closeButtonLabel: 'Cancel',
    size: 'md',
    shouldDismiss: async () => {
      await this.addOrganization();
      console.log('Checking if dismiss is allowed... for Organization');
      return this.isDismmissed;
    },
  };

  organizationUpdateModalConfig: ModalConfig = {
    modalTitle: 'Update Organization',
    dismissButtonLabel: 'Update',
    closeButtonLabel: 'Cancel',
    size: 'md',
    shouldDismiss: async () => {
      await this.addOrganization();
      console.log('Checking if dismiss is allowed... for Organization');
      return this.isDismmissed;
    },
  };

  regionModalConfig: ModalConfig = {
    modalTitle: 'Create Region',
    dismissButtonLabel: 'Submit',
    closeButtonLabel: 'Cancel',
    size: 'lg',
    shouldDismiss: () => {
      console.log('Checking if dismiss is allowed...for Region');
      return true;
    },
  };

  // Constructor
  constructor(private organizationService: OrganizationService, private cdr: ChangeDetectorRef, private toastr: ToastrService) { }

  // Lifecycle Methods
  async ngOnInit(): Promise<void> {
    await this.loadOrganizations();
  }

  async addOrganization() {
    this.isDismmissed = false;
    if (!this.newOrganization.name || this.newOrganization.name.length < 2) {
      this.toastr.error('Organization Name must be at least 2 characters long.', 'Validation Error');
      return;
    }
    const response = await this.organizationService.addOrganization(this.newOrganization);
    this.isDismmissed = response.isSucceeded;
    if (response.isSucceeded) {
      this.toastr.success(response.message, 'Success!');
      await this.loadOrganizations();
      this.newOrganization = new OrganizationDto();
    } else {
      this.toastr.error(response.message, 'Error!');
    }

  }

  async loadOrganizations(): Promise<void> {
    await this.organizationService.getOrganizations().subscribe({
      next: (response) => {
        this.organizations = response.data; // Assuming ApiResponse has a `data` field.
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching organizations:', err);
      }
    });
  }

  async openOrganizationModal() {
    this.newOrganization = new OrganizationDto();
    if (this.modalOrganization) {
      return await this.modalOrganization.open();
    } else {
      console.error('ModalOrganization is not available.');
    }
  }

  async openOrganizationUpdateModal(organization: Organization) {
    console.log('Organization:', organization);
    this.newOrganization = organization;
    this.organizationModalConfig.modalTitle = 'Update Organization';
    if (this.modalUpdateOrganization) {
      return await this.modalUpdateOrganization.open();
    } else {
      console.error('ModalUpdateOrganization is not available.');
    }
  }

  async openRegionModal() {
    if (this.modalRegion) {
      return await this.modalRegion.open();
    } else {
      console.error('ModalRegion is not available.');
    }
  }

  async changeOrganizationStatus(id: number) {
    const res = await this.organizationService.updateStatus(id);
    if (res.isSucceeded) {
      this.toastr.success(res.message, 'Success!');
    }
    else {
      this.toastr.error(res.message, 'Error!');
    }
  }
 
  deleteOrganization(id: number) {
    Swal.fire({
      title: 'Confirm Deletion',
      text: `This action will permanently delete the item. Are you sure you want to proceed?`,
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Yes!',
      cancelButtonColor: "#d33",
      cancelButtonText: 'No, cancel!',
    }).then(async (result) => {
      if (result.isConfirmed) {
        const res = await this.organizationService.deleteOrganization(id);
        if (res.isSucceeded) {
          this.toastr.success(res.message, 'Success!');
          this.loadOrganizations();
        }
        else {
          this.toastr.error(res.message, 'Error!');
        }
      }
    });
  }

}
