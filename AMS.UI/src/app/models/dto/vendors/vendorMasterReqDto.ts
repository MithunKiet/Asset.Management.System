export class VendorMasterReqDto {
    id: number = 0;
    name: string = '';
    code: string = '';
    sapCode?: string; // Optional field
    stateId?: number=0;
    address?: string;
    pan?: string='';
    gstNumber?: string='';
    contactPerson?: string='';
    contactNumber?: string='';
    emailId?: string;
    isMSME: boolean = false;       // Default false
    isAgreement: boolean = false;  // Default false
    agreementStartDate?: Date;
    agreementEndDate?: Date; 
    createdBy?: number;
    createdDate?: Date;
    constructor(init?: Partial<VendorMasterReqDto>) {
        Object.assign(this, init);
    }
}
