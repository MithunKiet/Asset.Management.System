import { ChangeDetectorRef, Component, ViewChild } from '@angular/core';
import { ToastrService } from 'ngx-toastr';
import { ModalComponent, ModalConfig } from 'src/app/_metronic/partials';
import { State } from 'src/app/models/dto/states/state';
import { StateRequestDto } from 'src/app/models/dto/states/stateRequestDto';
import { StateService } from 'src/app/services/states/state.service';
import Swal from 'sweetalert2';
import { SharedModule } from "../../../_metronic/shared/shared.module";
import { ModalsModule } from "../../../_metronic/partials/layout/modals/modals.module";

@Component({
  selector: 'app-state',
  templateUrl: './state.component.html',
  styleUrl: './state.component.scss'
})

export class StateComponent {

  newState: StateRequestDto = new StateRequestDto();
  states: State[] = [];
  isLoading = true;
  isDismmissed = true;


  // ViewChild References
  @ViewChild('modalState') private modalState: ModalComponent | undefined;
  @ViewChild('modalUpdateState') private modalUpdateState: ModalComponent | undefined;

  // Modal Configurations
  stateModalConfig: ModalConfig = {
    modalTitle: 'Create State',
    dismissButtonLabel: 'Add State',
    closeButtonLabel: 'Cancel',
    size: 'md',
    shouldDismiss: async () => {
      await this.addState();
      console.log('Checking if dismiss is allowed... for State');
      return this.isDismmissed;
    },
  };

  stateUpdateModalConfig: ModalConfig = {
    modalTitle: 'Update State',
    dismissButtonLabel: 'Update',
    closeButtonLabel: 'Cancel',
    size: 'md',
    shouldDismiss: async () => {
      await this.addState();
      console.log('Checking if dismiss is allowed... for State');
      return this.isDismmissed;
    },
  };


  // Constructor
  constructor(private cdr: ChangeDetectorRef, private toastr: ToastrService, private stateService: StateService) { }
  // Lifecycle Methods
  async ngOnInit(): Promise<void> {
    await this.loadStates();
  }

  async addState() {
    this.isDismmissed = false;
    if (!this.newState.code || this.newState.code.length < 2) {
      this.toastr.error('State Code must be at least 2 characters long.', 'Validation Error');
      return;
    }
    if (!this.newState.name || this.newState.name.length < 2) {
      this.toastr.error('State Name must be at least 2 characters long.', 'Validation Error');
      return;
    }
    const response = await this.stateService.addState(this.newState);
    this.isDismmissed = response.isSucceeded;
    if (response.isSucceeded) {
      this.toastr.success(response.message, 'Success!');
      await this.loadStates();
      this.newState = new StateRequestDto();
    } else {
      this.toastr.error(response.message, 'Error!');
    }

  }

  async changeStateStatus(id: number) {
    const res = await this.stateService.updateStatus(id);
    if (res.isSucceeded) {
      this.toastr.success(res.message, 'Success!');
    }
    else {
      this.toastr.error(res.message, 'Error!');
    }
  }
  async openStateModal() {
    this.newState = new StateRequestDto();
    if (this.modalState) {
      return await this.modalState.open();
    } else {
      console.error('ModalState is not available.');
    }
  }
  async openStateUpdateModal(region: State) {
    console.log('State:', region);
    this.newState = region;
    this.stateUpdateModalConfig.modalTitle = 'Update State';
    if (this.modalUpdateState) {
      return await this.modalUpdateState.open();
    } else {
      console.error('ModalUpdateState is not available.');
    }
  }

  deleteState(id: number) {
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
        const res = await this.stateService.deleteState(id);
        if (res.isSucceeded) {
          this.toastr.success(res.message, 'Success!');
          this.loadStates();
        }
        else {
          this.toastr.error(res.message, 'Error!');
        }
      }
    });
  }

  async loadStates(): Promise<void> {
    await this.stateService.getStates().subscribe({
      next: (response) => {
        this.states = response.data; // Assuming ApiResponse has a `data` field.
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching organizations:', err);
      }
    });
  }


}

