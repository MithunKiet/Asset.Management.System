import { DatePipe } from '@angular/common';
import { ChangeDetectorRef, Component } from '@angular/core';
import { AbstractControl, FormArray, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ColDef, GridApi, GridOptions, GridReadyEvent, IDatasource, IGetRowsParams, themeBalham } from 'ag-grid-community';
import { Modal } from 'bootstrap';
import { ToastrService } from 'ngx-toastr';
import { MultipleActionButtonComponent } from 'src/app/_metronic/partials/agGrid/multiple-action-button/multiple-action-button.component';
import { AssetProcurementService } from 'src/app/services/assets/asset-procurement.service';
import { AssetService } from 'src/app/services/assets/asset.service';
import { DepartmentService } from 'src/app/services/department/department.service';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-asset-procurement',
  templateUrl: './asset-procurement.component.html',
  styleUrl: './asset-procurement.component.scss'
})
export class AssetProcurementComponent {

  // #region Grid Configuration

  public theme = themeBalham;
  public rowHeight = 30;
  public gridHeight: string = '480px';
  public gridApi!: GridApi;

  public gridOptions: GridOptions = {
    rowModelType: 'infinite',
    pagination: true,
    paginationPageSize: 100,
    paginationPageSizeSelector: [100, 200, 300, 400, 500],
    cacheBlockSize: 100,
    maxBlocksInCache: 100,
    headerHeight: 30,
    groupHeaderHeight: 40
  };

  public defaultColDef: ColDef = {
    editable: true,
    width: 120,
    suppressSizeToFit: true,
    floatingFilter: true,
    filter: 'agTextColumnFilter',
    filterParams: {
      filterOptions: ['contains', 'equals'],
      maxNumConditions: 1
    }
  };

  public columnDefs: ColDef[] = [
    {
      headerName: 'Actions',
      field: 'actions',
      minWidth: 40,
      maxWidth: 60,
      editable: false,
      filter: false,
      pinned: 'left',
      cellRenderer: (params: any) => {
        const container = document.createElement('div');
        container.style.display = 'flex';
        container.style.gap = '8px';

        const editBtn = document.createElement('a');
        editBtn.innerHTML = `<i class="bi bi-pencil-square text-primary fs-4"></i>`;
        editBtn.title = 'Edit';
        editBtn.style.cursor = 'pointer';
        editBtn.onclick = () =>
          params.context.componentParent.onEdit(params.data);

        container.appendChild(editBtn);
        return container;
      }
    },
    { headerName: 'Requirement Code', field: 'requirementCode', sortable: true, filter: true, pinned: 'left' },
    {
      field: 'requestDate', filter: false, headerName: 'Request Date', pinned: 'left',
      cellRenderer: (params: any) => this.datePipe.transform(params.value, 'dd-MM-yyyy hh:mm a')
    },
    { headerName: 'Year', field: 'financialYear', sortable: true, filter: true, pinned: 'left' },
    { headerName: 'Asset', field: 'asset', sortable: true, filter: true, pinned: 'left', },
    { headerName: 'Department', field: 'department', sortable: true, filter: true },
    { headerName: 'Remarks', field: 'remarks', sortable: true, filter: true },

    {
      headerName: 'Unit Rate',
      field: 'unitRate',
      sortable: true,
      filter: 'agNumberColumnFilter',
      cellStyle: { textAlign: 'right' },
      valueFormatter: (params) => {
        const value = Number(params.value);
        return isNaN(value)
          ? ''
          : value.toLocaleString('en-IN', {
            minimumFractionDigits: 2,
            maximumFractionDigits: 2
          });
      }
    },
    {
      headerName: 'Planned Qty', field: 'plannedQty', sortable: false, filter: 'agNumberColumnFilter', minWidth: 60,
      maxWidth: 80, cellStyle: { textAlign: 'center' }
    },

    {
      headerName: 'Amount',
      field: 'amount',
      sortable: true,
      filter: 'agNumberColumnFilter',
      cellStyle: { textAlign: 'right' },
      valueFormatter: (params) => {
        const value = Number(params.value);
        return isNaN(value)
          ? ''
          : value.toLocaleString('en-IN', {
            minimumFractionDigits: 2,
            maximumFractionDigits: 2
          });
      }
    },

    {
      headerName: 'Alloc. Qty', field: 'allocatedQty', sortable: true, filter: false, minWidth: 60,
      maxWidth: 80, cellStyle: { textAlign: 'center' }
    },
    {
      headerName: 'Bal. Qty', field: 'balanceQty', sortable: true, filter: false, minWidth: 60,
      maxWidth: 80, cellStyle: { textAlign: 'center' }
    },
    { headerName: 'Key Number', field: 'keyNumber', sortable: true, filter: true },
    { headerName: 'OAS Code', field: 'oasCode', sortable: true, filter: true },
    { headerName: 'Purchase Order Number', field: 'purchaseOrderNumber', sortable: true, filter: true },
  ];

  clearAllFilters() {
    this.gridApi.setFilterModel(null);   // clears all filters
    this.gridApi.onFilterChanged();      // refresh grid after clearing
  }


  // #endregion


  // #region Constructor & Lifecycle

  constructor(
    private fb: FormBuilder,
    private datePipe: DatePipe,
    private assetService: AssetService,
    private departmentService: DepartmentService,
    private toastr: ToastrService,
    private cdr: ChangeDetectorRef,
    protected assetProcurementService: AssetProcurementService
  ) { }

  ngOnInit(): void {
    this.getAssetsByUserContext();
    this.getDepartment();
    this.initForm();
    this.generateYears();
    this.addRow();
  }

  // #endregion


  // #region State & Variables

  documentModal = 'Add Asset Procurement';
  submitText = 'Save';

  years: number[] = [];
  currentYear = new Date().getFullYear();

  public assets: any[] = [];
  public departments: any[] = [];

  assetProcurementForm!: FormGroup;

  // #endregion


  // #region Form Initialization

  initForm(): void {
    this.assetProcurementForm = this.fb.group({
      headerId: [0],
      year: [this.currentYear, Validators.required],
      assetId: [0, [Validators.required, Validators.min(1)]],
      oasCode: [''],
      purchaseOrder: [''],
      rows: this.fb.array([], Validators.required)
    });
  }

  get rows(): FormArray {
    return this.assetProcurementForm.get('rows') as FormArray;
  }

  // #endregion


  // #region Dynamic Rows

  createRow(): FormGroup {
    return this.fb.group({
      departmentId: [0, [Validators.required, Validators.min(1)]],
      unitRate: [null, [Validators.required, Validators.min(1)]],
      qty: [null, [Validators.required, Validators.min(1)]],
      amount: [{ value: 0, disabled: true }],
      keyNumber: [''],
      remarks: ['']
    });
  }

  addRow(): void {
    const row = this.createRow();
    this.rows.push(row);
    this.setupRowCalculation(row);
  }

  removeRow(index: number): void {
    this.rows.removeAt(index);
  }

  setupRowCalculation(row: FormGroup): void {
    const unitRateCtrl = row.get('unitRate');
    const qtyCtrl = row.get('qty');
    const amountCtrl = row.get('amount');

    unitRateCtrl?.valueChanges.subscribe(() =>
      this.calculateAmount(unitRateCtrl, qtyCtrl, amountCtrl)
    );

    qtyCtrl?.valueChanges.subscribe(() =>
      this.calculateAmount(unitRateCtrl, qtyCtrl, amountCtrl)
    );
  }

  calculateAmount(
    unitRateCtrl: AbstractControl | null,
    qtyCtrl: AbstractControl | null,
    amountCtrl: AbstractControl | null
  ): void {
    const unitRate = Number(unitRateCtrl?.value) || 0;
    const qty = Number(qtyCtrl?.value) || 0;
    amountCtrl?.setValue(unitRate * qty, { emitEvent: false });
  }

  // #endregion


  // #region Grid Datasource

  onGridReady(params: GridReadyEvent): void {
    this.gridApi = params.api;
    this.gridApi.setGridOption('context', { componentParent: this });
    this.gridApi.setGridOption('datasource', this.buildDatasource());
  }

  private buildDatasource(): IDatasource {
    return {
      getRows: (params: IGetRowsParams) => {
        const pageIndex = params.startRow / (params.endRow - params.startRow);
        const pageSize = params.endRow - params.startRow;

        const filters = this.gridApi.getFilterModel();
        const sorting = this.gridApi
          .getColumnState()
          .filter(c => c.sort)
          .map(c => `${c.colId} ${c.sort}`)
          .join(',');

        this.assetProcurementService
          .getAssetProcurements(pageIndex + 1, pageSize, sorting, filters)
          .subscribe({
            next: res => {
              const totalItems = res.headers?.get('pagination')
                ? JSON.parse(res.headers.get('pagination')).totalItems
                : 0;
              params.successCallback(res.body, totalItems);
            },
            error: () => {
              this.toastr.error('Failed to fetch models');
              params.failCallback();
            }
          });
      }
    };
  }

  // #endregion

  //#region  loadAssetProcurementForEditById

  loadAssetProcurementForEditById(id: number): void {
    this.assetProcurementService.getById(id).subscribe({
      next: res => {
        this.populateassetProcurementForm(res.data);
        this.cdr.detectChanges();
      },
      error: () => this.toastr.error('Failed to fetch model')
    });
  }

  private populateassetProcurementForm(data: any): void {
    const header = data.header;
    const details = data.details ?? [];

    // 🔹 Always enable first (important for reuse)
    this.assetProcurementForm.get('oasCode')?.enable({ emitEvent: false });
    this.assetProcurementForm.get('purchaseOrder')?.enable({ emitEvent: false });

    /*----------------------------------------------------
      1️⃣ Patch HEADER
    ----------------------------------------------------*/
    this.assetProcurementForm.patchValue({
      headerId: header.id,
      year: Number(header.financialYear),
      assetId: header.assetMasterId,
      oasCode: header.oasCode,
      purchaseOrder: header.purchaseOrderNumber
    });

    /*----------------------------------------------------
      2️⃣ Disable based on business rule
         (Once value exists → lock)
    ----------------------------------------------------*/
    if (header.oasCode) {
      this.assetProcurementForm.get('oasCode')?.disable({ emitEvent: false });
    }
    if (header.purchaseOrderNumber) {
      this.assetProcurementForm.get('purchaseOrder')?.disable({ emitEvent: false });
    }

    /*----------------------------------------------------
      3️⃣ Reset DETAIL rows
    ----------------------------------------------------*/
    this.rows.clear();

    details.forEach((d: any) => {
      const row = this.fb.group({
        departmentId: [d.departmentId, Validators.required],
        unitRate: [d.unitRate, [Validators.required, Validators.min(1)]],
        qty: [d.plannedQty, [Validators.required, Validators.min(1)]],
        amount: [{ value: d.amount, disabled: true }],
        keyNumber: [d.keyNumber],
        remarks: [d.remarks]
      });

      this.rows.push(row);
      this.setupRowCalculation(row);
    });

    /*----------------------------------------------------
      4️⃣ Reset form state (no async hack)
    ----------------------------------------------------*/
    this.assetProcurementForm.markAsPristine();
    this.assetProcurementForm.markAsUntouched();
  }

  //#endregion

  // #region Modal Handling

  openAddModal(): void {
    this.documentModal = 'Add Asset Procurement';
    this.submitText = 'Save';

    this.assetProcurementForm.reset({
      year: this.currentYear,
      assetId: 0
    });

    this.rows.clear();
    this.addRow();

    this.cdr.detectChanges();
    this.showModal('addAssetProcurementModal');
  }

  private onEdit(data: any): void {
    this.documentModal = 'Update Asset Procurement';
    this.submitText = 'Update';

    this.loadAssetProcurementForEditById(data.assetProcurementHeaderId);
    this.cdr.detectChanges();
    this.showModal('addAssetProcurementModal');
  }

  showModal(id: string): void {
    const modalEl = document.getElementById(id);
    if (modalEl) {
      new Modal(modalEl, { backdrop: true }).show();
    }
  }

  closeModal(id: string): void {
    (document.activeElement as HTMLElement)?.blur();

    const modalEl = document.getElementById(id);
    if (modalEl) {
      const modal = Modal.getInstance(modalEl) || new Modal(modalEl);
      modal.hide();
    }
  }

  // #endregion


  // #region Dropdown Data

  async getAssetsByUserContext(): Promise<void> {
    this.assets = [];
    this.assetService.fetchAssetsByUserContext().subscribe({
      next: res => {
        this.assets = res.data;
        this.cdr.detectChanges();
      },
      error: err => console.error('Error fetching assets:', err)
    });
  }

  getDepartment(): void {
    this.departments = [];
    this.departmentService.fetchDepartmentsByUserContext().subscribe({
      next: res => {
        this.departments = res.data;
        this.cdr.detectChanges();
      },
      error: err => console.error('Error fetching departments:', err)
    });
  }

  private generateYears(): void {
    const startYear = this.currentYear - 10;
    const endYear = this.currentYear + 5;

    for (let y = endYear; y >= startYear; y--) {
      this.years.push(y);
    }
  }

  // #endregion


  // #region Validation Helpers

  hasError(row: AbstractControl, controlName: string, error: string): boolean {
    const control = row.get(controlName);
    return !!(control && control.touched && control.hasError(error));
  }

  hasTopError(controlName: string, error: string): boolean {
    const c = this.assetProcurementForm.get(controlName);
    return !!(c && c.touched && c.hasError(error));
  }

  // #endregion


  // #region Save

  async onSave() {
    // if (!this.assetProcurementForm.dirty) {
    //   this.toastr.info('No changes detected');
    //   return;
    // }
    if (this.assetProcurementForm.invalid) {
      this.assetProcurementForm.markAllAsTouched();
      return;
    }

    const raw = this.assetProcurementForm.getRawValue();

    const payload = {
      headerId: raw.headerId ?? 0,
      financialYear: raw.year.toString(),
      assetMasterId: raw.assetId,
      oasCode: raw.oasCode,
      purchaseOrder: raw.purchaseOrder,
      details: raw.rows.map((r: any) => ({
        departmentId: r.departmentId,
        unitRate: r.unitRate,
        plannedQty: r.qty,
        keyNumber: r.keyNumber,
        remarks: r.remarks
      }))
    };
    const result = await Swal.fire({
      title: 'Confirm Save',
      text: 'Are you sure you want to save this asset requirement?',
      icon: 'question',
      showCancelButton: true,
      confirmButtonText: 'Yes, Save',
      cancelButtonText: 'Cancel',
      reverseButtons: true,
      allowOutsideClick: false
    });


    if (result.isConfirmed) {
      this.assetProcurementService
        .saveAssetProcurement(payload)
        .subscribe({
          next: res => {
            if (res.isSucceeded) {
              this.toastr.success(res.message || 'Saved successfully');
              this.closeModal('addAssetProcurementModal');
              this.gridApi?.refreshInfiniteCache();
            } else {
              this.toastr.warning(res.message || 'Operation failed');
            }
          },
          error: () => {
            this.toastr.error('Something went wrong. Please try again.');
          }
        });
    }
  }

  // #endregion
  // #region Export Excel

  downloadProcurementExcel() {
    const filters = this.gridApi.getFilterModel();
    const sorting =
      this.gridApi
        .getColumnState()
        .filter(col => col.sort)
        .map(col => `${col.colId} ${col.sort}`)
        .join(',') || 'Id asc';

    this.assetProcurementService.exportRequestExcelFile(sorting, filters)
      .subscribe({
        next: (data: Blob) => {
          const fileName = `AssetProcurement_${new Date().getTime()}.xlsx`;
          const blobUrl = URL.createObjectURL(data);

          const link = document.createElement('a');
          link.href = blobUrl;
          link.download = fileName;
          link.click();

          URL.revokeObjectURL(blobUrl);
        },
        error: err => console.error('Error downloading Excel file:', err),
      });
  }
  // #endregion
}

