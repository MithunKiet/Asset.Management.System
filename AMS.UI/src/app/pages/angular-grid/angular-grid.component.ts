import { ChangeDetectorRef, Component } from '@angular/core';

import { HttpClient, HttpClientModule } from "@angular/common/http";
import { AgGridAngular } from "ag-grid-angular";
import {
  AllCommunityModule,
  ClientSideRowModelModule,
  ColDef,
  ColGroupDef,
  GridApi,
  GridOptions,
  GridReadyEvent,
  ModuleRegistry,
  NumberEditorModule,
  NumberFilterModule,
  PaginationModule,
  RowSelectionModule,
  RowSelectionOptions,
  TextEditorModule,
  TextFilterModule,
  ValidationModule,
  createGrid,
} from "ag-grid-community";
ModuleRegistry.registerModules([
  NumberEditorModule,
  TextEditorModule,
  TextFilterModule,
  NumberFilterModule,
  RowSelectionModule,
  PaginationModule,
  ClientSideRowModelModule,
  ValidationModule /* Development Only */,
]);
import { IOlympicData} from './interface';
import { DepartmentService } from 'src/app/services/department/department.service';



ModuleRegistry.registerModules([AllCommunityModule]);
 
@Component({
  selector: 'app-angular-grid',
  
  templateUrl: './angular-grid.component.html',
  styleUrl: './angular-grid.component.scss'
})
export class AngularGridComponent {
  public columnDefs: ColDef[] = [
    {
      field: "athlete",
      minWidth: 170,
    },
    { field: "age" },
    { field: "country" },
    { field: "year" },
    { field: "date" },
    { field: "sport" },
    { field: "gold" },
    { field: "silver" },
    { field: "bronze" },
    { field: "total" },
  ];
  public defaultColDef: ColDef = {
    editable: true,
    filter: true,
    flex: 1,
    minWidth: 100,
    
  };
  public rowSelection: RowSelectionOptions | "single" | "multiple" = {
    mode: "multiRow",
    groupSelects: "descendants",
  };
  
  public rowData: IOlympicData[] = [];


  constructor(private http: HttpClient, private departmentService: DepartmentService, private cdr: ChangeDetectorRef) {}

  onGridReady(params: GridReadyEvent<IOlympicData>) {
    this.http
      .get<IOlympicData[]>("https://localhost:7062/api/v1/fake/get-olympic-data")
      .subscribe({
        next: (data) => {
          console.log('Fetched data:', data);
          this.rowData = data;
          this.cdr.detectChanges(); // 
        },
        error: (err) => {
          console.error('Error fetching data:', err);
        },
      });
  }
  
   
}
