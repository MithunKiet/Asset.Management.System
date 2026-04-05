import { DatePipe } from '@angular/common';
import { ChangeDetectorRef, Component } from '@angular/core';
import { ColDef, GridApi, GridOptions, GridReadyEvent, IGetRowsParams, themeBalham } from 'ag-grid-community';
import { Modal } from 'bootstrap';
import { ToastrService } from 'ngx-toastr';
import { MastersService } from 'src/app/services/masters/masters.service';
import { WarehouseService } from 'src/app/services/warehouse/warehouse.service';
import Swal from 'sweetalert2';
@Component({
  selector: 'app-problem-master',
  templateUrl: './problem-master.component.html',
  styleUrl: './problem-master.component.scss'
})
export class ProblemMasterComponent {

  //#region === Properties ===

  public gridApi!: GridApi;
  public rowHeight = 28;
  public theme = themeBalham;

  documentModal = "Add Problem";
  submitText = "Save";

  problemPayload: any = {
    id: 0,
    name: "",
  };

  //#endregion

  //#region === Constructor ===

  constructor(
    private cdr: ChangeDetectorRef,
    private toastr: ToastrService,
    private datePipe: DatePipe,
    private warehouseService: WarehouseService,
    private mastersService: MastersService,
  ) { }

  //#endregion

  //#region === Grid Settings ===

  public defaultColDef: ColDef = {
    editable: true,
    suppressSizeToFit: true,
    filter: 'agTextColumnFilter',
    filterParams: { filterOptions: ['contains'], maxNumConditions: 1 },
  };

  public columnDefs: ColDef[] = [
    {
      headerName: 'Actions',
      field: 'actions',
      minWidth: 120,
      maxWidth: 140,
      editable: false,
      cellRenderer: (params: any) => {
        const container = document.createElement('div');
        container.style.display = "flex";
        container.style.gap = "8px";

        const editBtn = document.createElement('a');
        editBtn.innerHTML = `<i class="bi bi-pencil-square text-primary fs-4"></i>`;
        editBtn.title = "Edit";
        editBtn.style.cursor = "pointer";
        editBtn.onclick = () => params.context.componentParent.onEdit(params.data);

        const deleteBtn = document.createElement('a');
        deleteBtn.innerHTML = `<i class="bi bi-trash text-danger fs-4"></i>`;
        deleteBtn.title = "Delete";
        deleteBtn.style.cursor = "pointer";
        deleteBtn.onclick = () => params.context.componentParent.onDelete(params.data);

        container.appendChild(editBtn);
        container.appendChild(deleteBtn);

        return container;
      }
    },

    { field: 'name', headerName: 'Name', minWidth: 120 },
    { field: 'isActive', headerName: 'IsActive', minWidth: 120 },

    {
      field: 'createdDate',
      headerName: 'Created Date',
      filter: false,
      cellRenderer: (params: any) =>
        this.datePipe.transform(params.value, 'dd-MM-yyyy')
    }
  ];

  public gridOptions: GridOptions = {
    headerHeight: 30,
    groupHeaderHeight: 40,
    context: { componentParent: this }
  };

  //#endregion

  //#region === Grid Events ===

  public onGridReady(params: GridReadyEvent): void {
    this.gridApi = params.api;
    this.gridApi.setGridOption('context', { componentParent: this });
    this.loadProblems();
  }

  //#endregion

  //#region === CRUD Operations ===

  private loadProblems(): void {
    this.mastersService.fetchProblems().subscribe({
      next: response => {
        this.gridApi.setGridOption('rowData', response.data);
      },
      error: () => this.toastr.error('Failed to fetch problem records'),
    });
  }

  private onEdit(data: any): void {
    this.documentModal = "Update Problem";
    this.submitText = "Update";

    this.problemPayload.id = data.id;
    this.problemPayload.name = data.name;

    this.cdr.detectChanges();
    this.showModal('addProblemModal');
  }

  private async onDelete(data: any): Promise<void> {
    if (!data?.id) {
      this.toastr.error("Invalid record selected.", "Error!");
      return;
    }

    const result = await Swal.fire({
      title: 'Are you sure?',
      text: `Do you really want to delete "${data.name}"?`,
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Yes, Delete',
      cancelButtonText: 'Cancel',
    });

    if (!result.isConfirmed) return;

    const response = await this.mastersService.deleteProblem(data.id);

    if (response.isSucceeded) {
      this.toastr.success(response.message, 'Deleted!');
      this.loadProblems();
    } else {
      this.toastr.error(response.message, 'Failed!');
    }
  }

  //#endregion

  //#region === Modal Handling ===

  openAddModal(): void {
    this.documentModal = "Add Problem";
    this.submitText = "Save";

    this.problemPayload = { id: 0, name: "" };

    this.cdr.detectChanges();
    this.showModal('addProblemModal');
  }

  showModal(id: string): void {
    const modalEl = document.getElementById(id);
    if (modalEl) new Modal(modalEl, { backdrop: true }).show();
  }

  closeModal(id: string): void {
    const modalEl = document.getElementById(id);
    if (modalEl) {
      const modal = Modal.getInstance(modalEl) || new Modal(modalEl);
      modal.hide();
    }
  }

  //#endregion

  //#region === Save (Add / Update) ===

  async saveProblem() {

    if (!this.problemPayload.name?.trim()) {
      this.toastr.error('Please enter problem name', 'Validation!');
      return;
    }

    const result = await Swal.fire({
      title: 'Are you sure?',
      text: this.problemPayload.id > 0
        ? 'Do you want to update this problem?'
        : 'Do you want to add this problem?',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Yes',
      cancelButtonText: 'Cancel',
    });

    if (!result.isConfirmed) return;

    const response = await this.mastersService.upsertProblem(this.problemPayload);

    if (response.isSucceeded) {
      this.toastr.success(response.message, 'Success!');
      this.closeModal('addProblemModal');
      this.loadProblems();
    } else {
      this.toastr.error(response.message, 'Error!');
    }
  }

  //#endregion

}


