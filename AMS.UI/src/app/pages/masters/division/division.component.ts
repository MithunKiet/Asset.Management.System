import { ChangeDetectorRef, Component, ViewChild } from '@angular/core';
import { ToastrService } from 'ngx-toastr';
import { ModalComponent, ModalConfig } from 'src/app/_metronic/partials';
import Swal from 'sweetalert2';
import { DivisionRequestDto } from 'src/app/models/dto/division/divisionRequestDto';
import { Division } from 'src/app/models/dto/division/division';
import { DivisionService } from 'src/app/services/divisions/divisions.service';




@Component({
  selector: 'app-division',
  templateUrl: './division.component.html',
  styleUrl: './division.component.scss'
})


export class DivisionComponent {
  newDivision: DivisionRequestDto = new DivisionRequestDto();
  divisions: Division[] = [];
  isDismmissed = true;

  constructor(private cdr: ChangeDetectorRef, private tostr: ToastrService, private divisionService: DivisionService) { }
  async ngOnInit(): Promise<void> {
    await this.loadDivisions();
  }


  // View Child Refrences
  @ViewChild('modalDivision') private modalDivision: ModalComponent | undefined;
  @ViewChild('modalUpdateDivision') private modalUpdateDivision: ModalComponent | undefined;

  divisionModalConfig: ModalConfig = {
    modalTitle: 'Create Division',
    dismissButtonLabel: 'Add Division',
    closeButtonLabel: 'Cancel',
    size: 'md',
    shouldDismiss: async () => {
      await this.AddDivision();
      return this.isDismmissed;
    },

  };

  // Update Model Configuration
  divisionUpdateModalConfig: ModalConfig = {
    modalTitle: 'Update Division',
    dismissButtonLabel: 'Update',
    closeButtonLabel: 'Cancel',
    size: 'md',
    shouldDismiss: async () => {
      await this.AddDivision();
      return this.isDismmissed;
    },
  };


  async loadDivisions(): Promise<void> {
    this.divisionService.fetchDivisions().subscribe({
      next: (response) => {
        console.log(response);
        this.divisions = response.data;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Error fetching organizations:', err);
      }
    });
  }

  async AddDivision() {
    this.isDismmissed = false;
    console.log(this.newDivision)
    if (!this.newDivision.name || this.newDivision.name.length < 2) {
      this.tostr.error('Division name must be atleast 2 characters long', 'Validation Error');
      return false;
    }
    if (!this.newDivision.code || this.newDivision.code.length < 2) {
      this.tostr.error('Division code must be atleast 2 characters long', 'Validation Error');
      return false;
    }
    const response = await this.divisionService.addDivision(this.newDivision);
    this.isDismmissed = response.isSucceeded;
    if (response.isSucceeded) {
      this.tostr.success(response.message, 'Success!');
      await this.loadDivisions();
      this.newDivision = new DivisionRequestDto();
    }
    else {
      this.tostr.error(response.message, 'Error!');
    }
  }

  async openDivisionModal() {
    this.newDivision = new DivisionRequestDto();
    if (this.modalDivision) {
      return await this.modalDivision.open();
    } else {
      console.error('modalDivision is not available.');
    }
  }

  async openDivisionUpdateModal(division: Division) {
    console.log('Division:', division);
    this.newDivision = division;
    this.divisionUpdateModalConfig.modalTitle = 'Update Division'
    if (this.modalUpdateDivision) {
      return await this.modalUpdateDivision.open();
    } else {
      console.error('modalUpdateDivision is not available.');
    }
  }

  deleteDivision(id: number) {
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
        const res = await this.divisionService.deleteDivision(id);
        if (res.isSucceeded) {
          this.tostr.success(res.message, 'Success!');
          this.loadDivisions();
        }
        else {
          this.tostr.error(res.message, 'Error!');
        }
      }
    });
  }

  async changeDivisionStatus(id: number) {
    const res = await this.divisionService.updateStatus(id);
    if (res.isSucceeded) {
      this.tostr.success(res.message, 'Success!');
    }
    else {
      this.tostr.error(res.message, 'Error!');
    }
  }
}
