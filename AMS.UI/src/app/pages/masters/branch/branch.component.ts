import { ChangeDetectorRef, Component, ViewChild } from '@angular/core';
import { ToastrService } from 'ngx-toastr';
import { ModalComponent, ModalConfig } from 'src/app/_metronic/partials';
import { IBranch } from 'src/app/models/dto/branch/branch';
import { BranchRequestDto } from 'src/app/models/dto/branch/branchRequestDto';
import { Region } from 'src/app/models/dto/region/region';
import { State } from 'src/app/models/dto/states/state';
import { BranchService } from 'src/app/services/branches/branch.service';
import { RegionService } from 'src/app/services/regions/region.service';
import { StateService } from 'src/app/services/states/state.service';
import Swal from 'sweetalert2';
@Component({
  selector: 'app-branch',
  templateUrl: './branch.component.html',
  styleUrl: './branch.component.scss'
})
export class BranchComponent {
  newBranch: BranchRequestDto = new BranchRequestDto();
  branches: IBranch[] = [];
  regions: Region[] = [];
  states: State[] = [];

  isLoading = true;
  isDismmissed = true;
  constructor(private cdr: ChangeDetectorRef, private toastr: ToastrService, private regionService: RegionService, private stateService: StateService, private branchService: BranchService) { }
  async ngOnInit(): Promise<void> {
    await this.loadBranches();
    await this.loadRegions();
    await this.loadStates();
  }
  // ViewChild References
  @ViewChild('modalBranch') private modalBranch: ModalComponent | undefined;
  @ViewChild('modalUpdateBranch') private modalUpdateBranch: ModalComponent | undefined;

  // Modal Configurations
  branchModalConfig: ModalConfig = {
    modalTitle: 'Create Branch',
    dismissButtonLabel: 'Add Branch',
    closeButtonLabel: 'Cancel',
    size: 'md',
    shouldDismiss: async () => {
      await this.addBranch();

      return this.isDismmissed;
    },
  };

  branchUpdateModalConfig: ModalConfig = {
    modalTitle: 'Update Branch',
    dismissButtonLabel: 'Update',
    closeButtonLabel: 'Cancel',
    size: 'md',
    shouldDismiss: async () => {
      await this.addBranch();
      return this.isDismmissed;
    },
  };

  async loadRegions(): Promise<void> {
    this.regionService.getRegions().subscribe({
      next: (response) => {
        this.regions = response.data; // Assuming ApiResponse has a `data` field.
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching organizations:', err);
      }
    });
  }

  async loadStates(): Promise<void> {
    this.stateService.getStates().subscribe({
      next: (response) => {
        this.states = response.data; // Assuming ApiResponse has a `data` field.
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching organizations:', err);
      }
    });
  }

  async loadBranches(): Promise<void> {
    this.branchService.fetchBranches().subscribe({
      next: (response) => {
        console.log(response);
        this.branches = response.data; // Assuming ApiResponse has a `data` field.
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching organizations:', err);
      }
    });
  }

  async addBranch() {
    this.isDismmissed = false;
    console.log(this.newBranch)
    if (this.newBranch.regionId === 0) {
      this.toastr.error('Please select a valid region.', 'Validation Error');
      return false;
    }
    if (this.newBranch.stateId === 0) {
      this.toastr.error('Please select a valid state.', 'Validation Error');
      return false;
    }
    if (!this.newBranch.name || this.newBranch.name.trim().length < 2) {
      this.toastr.error('Branch name must be at least 2 characters long.', 'Validation Error');
      return false;
    }
    const response = await this.branchService.addBranch(this.newBranch);
    this.isDismmissed = response.isSucceeded;
    if (response.isSucceeded) {
      this.toastr.success(response.message, 'Success!');
      await this.loadBranches();
      this.newBranch = new BranchRequestDto();
    } else {
      this.toastr.error(response.message, 'Error!');
    }

  }

  async changeBranchStatus(id: number) {
    const res = await this.branchService.updateStatus(id);
    if (res.isSucceeded) {
      this.toastr.success(res.message, 'Success!');
    }
    else {
      this.toastr.error(res.message, 'Error!');
    }
  }

  async openBranchModal() {
    this.newBranch =new BranchRequestDto();
    if (this.modalBranch) {
      return await this.modalBranch.open();
    } else {
      console.error('ModalRegion is not available.');
    }
  }

  async openBranchUpdateModal(branch: IBranch) {
    console.log('Branch:', branch);
    this.newBranch = branch;
    this.branchUpdateModalConfig.modalTitle = 'Update Branch';
    if (this.modalUpdateBranch) {
      return await this.modalUpdateBranch.open();
    } else {
      console.error('modalUpdateBranch is not available.');
    }
  }

  deleteBranch(id: number) {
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
        const res = await this.branchService.deleteBranch(id);
        if (res.isSucceeded) {
          this.toastr.success(res.message, 'Success!');
          this.loadBranches();
        }
        else {
          this.toastr.error(res.message, 'Error!');
        }
      }
    });
  }

  
}
