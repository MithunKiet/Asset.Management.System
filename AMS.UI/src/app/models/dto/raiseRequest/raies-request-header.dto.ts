import { validateVerticalPosition } from "@angular/cdk/overlay";

export interface RaiesRequestHeader {
  id: number;
  raiesRequestHeaderId: number;
  requestNumber: string;
  itemName: string,
  quantity: number,
  remarks: string,
  requestDate: string; // ISO Date string
  departmentalApproverUserId: number | null;
  departmentHOD: string;
  departmentalApprovalStatusId: number;
  departmentalApprovalStatus: string;
  departmentalApprovalDate: string | null;
  itDepartmentHODUserId: number | null;
  ithod: string;
  itDepartmentHODApprovalStatusId: number;
  itDepartmentHODApprovalStatus: string;
  itDepartmentHODApprovalDate: string | null;
  adminApproverUserId: number | null;
  adminUser: string;
  adminApprovalStatus: string | null;
  adminApprovalDate: string | null;
  adminRemarks: string;
  requestStatusId: number | null;
  requestStatus: string;
  completedDate: string | null;
  isActive: boolean;
  organizationId: number;
  organization: string;
  departmentId: number;
  departmentName: string;
  createdBy: number;
  requestUser: string;
  workdayId: string;
  employeeCode: string;
  userName: string;
  requestDepartment: string;
  lastAllocationDate: string | null;
  ReplacementCycleInYears: number | null;
  createdDate: string;
  updatedBy: number | null;
  updatedDate: string | null;
  isDeleted: boolean;
  deletedBy: number | null;
  deletedDate: string | null;
  selected?: boolean;
}
