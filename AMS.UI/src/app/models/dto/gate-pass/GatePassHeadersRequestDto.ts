export class GatePassHeadersRequestDto {
  id: number;
  organizationId: number;
  departmentId: number;
  gatePassCreationDate: Date;

  returnType: string;           
  transportationMode: string;     // "Porter" / "Truck"

  expectedDateOfReturn: Date | null;
  actualDateOfReturn: Date | null;

  materialBeingSentTo: string;
  personName: string;
  emailId: string;
  mobileNumber: string;
  remark: string;
  vendorId: string;

  approvedByAdmin: boolean;
  approvedByITHod: boolean;

  adminId: number;
  itHodId: number;

  adminApprovalDate: Date | null;
  itHodApprovalDate: Date | null;

  isActive: boolean;
  displayOrder: number;

  createdBy: string;
  createdDate: Date;

  updatedBy: string;
  updatedDate: Date | null;

  isDeleted: boolean;
  deletedBy: string;
  deletedDate: Date | null;

   constructor(data?: Partial<GatePassHeadersRequestDto>) {
        if (data) {
            Object.assign(this, data);
        }
    }

}
