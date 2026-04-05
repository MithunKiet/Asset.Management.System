export interface ViewDatacardInventoryView {
  id: number;
  serviceProvider: string;
  datacardNumber: number;
  simNumber: string;
  rental: number;
  connectionType: string;
  dateofIssue: string;
  suspendedDate?: string | null;

  // Current Assigned User
  lastUserId?: number | null;
  workdayId?: string | null;
  employeeCode?: string | null;
  lastAssignedUser?: string | null;
  email?: string | null;
  designationId?: number | null;
  hrPosition: string;
  contactNumber?: string | null;
  allocatedDate?: string | null;
  userDatacardTransactionId?: number | null;

  // Previously Assigned User
  previouslyUserId?: number | null;
  previouslyUser: string;
  returnedDate?: string | null;
  returnedToUserId?: number | null;
  returnedToUser?: string | null;

  // Organization Info
  departmentId: number;
  department: string;
  organizationId: number;
  organization: string;

  // Record Info
  isActive?: boolean | null;
  createdBy: number;
  createdDate: string;
  updatedBy?: number | null;
  updatedDate?: string | null;
  isDeleted: boolean;
  deletedBy?: number | null;
  deletedDate?: string | null;
}
