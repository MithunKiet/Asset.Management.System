import { ChangeDetectorRef, Component, ViewChild } from '@angular/core';
import { RegionRequestDto } from 'src/app/models/dto/region/regionRequestDto';
import { Region } from 'src/app/models/dto/region/region';
import { ModalComponent, ModalConfig } from 'src/app/_metronic/partials';
import { ToastrService } from 'ngx-toastr';
import { RegionService } from 'src/app/services/regions/region.service';
import Swal from 'sweetalert2';
@Component({
  selector: 'app-region',
  templateUrl: './region.component.html',
  styleUrl: './region.component.scss'
})
export class RegionComponent {

  newRegion: RegionRequestDto = new RegionRequestDto();
  regions: Region[] = [];
  isLoading = true;
  isDismmissed = true;


  // ViewChild References
  @ViewChild('modalRegion') private modalRegion: ModalComponent | undefined;
  @ViewChild('modalUpdateRegion') private modalUpdateRegion: ModalComponent | undefined;

  // Modal Configurations
  regionModalConfig: ModalConfig = {
    modalTitle: 'Create Region',
    dismissButtonLabel: 'Add Region',
    closeButtonLabel: 'Cancel',
    size: 'md',
    shouldDismiss: async () => {
      await this.addRegion();
      console.log('Checking if dismiss is allowed... for Region');
      return this.isDismmissed;
    },
  };

  regionUpdateModalConfig: ModalConfig = {
    modalTitle: 'Update Region',
    dismissButtonLabel: 'Update',
    closeButtonLabel: 'Cancel',
    size: 'md',
    shouldDismiss: async () => {
      await this.addRegion();
      console.log('Checking if dismiss is allowed... for Region');
      return this.isDismmissed;
    },
  };


  // Constructor
  constructor(private cdr: ChangeDetectorRef, private toastr: ToastrService, private regionService: RegionService) { }
  // Lifecycle Methods
  async ngOnInit(): Promise<void> {
    await this.loadRegions();
  }
  async addRegion() {
    this.isDismmissed = false;
    if (!this.newRegion.name || this.newRegion.name.length < 2) {
      this.toastr.error('Region Name must be at least 2 characters long.', 'Validation Error');
      return;
    }
    const response = await this.regionService.addRegion(this.newRegion);
    this.isDismmissed = response.isSucceeded;
    if (response.isSucceeded) {
      this.toastr.success(response.message, 'Success!');
      await this.loadRegions();
      this.newRegion = new RegionRequestDto();
    } else {
      this.toastr.error(response.message, 'Error!');
      await this.loadRegions();

    }

  }
  
  async changeRegionStatus(id: number) {
    const res = await this.regionService.updateStatus(id);
    if (res.isSucceeded) {
      this.toastr.success(res.message, 'Success!');
    }
    else {
      this.toastr.error(res.message, 'Error!');
    }
  }
  async openRegionModal() {
    this.newRegion = new RegionRequestDto();
    if (this.modalRegion) {
      return await this.modalRegion.open();
    } else {
      console.error('ModalRegion is not available.');
    }
  }
  async openRegionUpdateModal(region: Region) {
    console.log('Region:', region);
    this.newRegion = region;
    this.regionUpdateModalConfig.modalTitle = 'Update Region';
    if (this.modalUpdateRegion) {
      return await this.modalUpdateRegion.open();
    } else {
      console.error('ModalUpdateRegion is not available.');
    }
  }

  deleteRegion(id: number) {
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
        const res = await this.regionService.deleteRegion(id);
        if (res.isSucceeded) {
          this.toastr.success(res.message, 'Success!');
          this.loadRegions();
        }
        else {
          this.toastr.error(res.message, 'Error!');
        }
      }
    });
  }

  async loadRegions(): Promise<void> {
    await this.regionService.getRegions().subscribe({
      next: (response) => {
        this.regions = response.data; // Assuming ApiResponse has a `data` field.
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching organizations:', err);
      }
    });
  }


}
