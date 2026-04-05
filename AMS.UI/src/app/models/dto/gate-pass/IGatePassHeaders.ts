export interface IGatePassHeader {
  id: number;
  organizationId?: number;
  departmentId?: number;
  organizationName: string;
  departmentName: string;
  itHodName: string;
  adminName: string;
  gatePassCreationDate?: Date;
  returnType: string;
  transportationMode: string;
  expectedDateOfReturn?: Date;
  actualDateOfReturn?: Date;
  materialBeingSentTo: string;
  personName: string;
  emailId: string;
  mobileNumber: string;
  remark: string;
  adminId?: number;
  itHodId?: number;
  isActive: boolean;
  isDeleted: boolean;
}
