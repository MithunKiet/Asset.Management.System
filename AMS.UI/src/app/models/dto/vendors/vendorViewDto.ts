export class VendorMasterReqDto {
    id: number = 0;
    name: string = '';
    code: string = '';
    sapCode?: string; // Optional field
    stateId?: number;
    stateName?: string;
    address?: string;
    pan?: string= '';
    gstNumber?: string= '';
    contactPerson?: string;
    contactNumber?: string;
    emailId?: string;
    isMSME: boolean = false;       // Default false
    isAgreement: boolean = false;  // Default false
    agreementEndDate?: Date;       // Nullable Date
    createdBy?: number;
    constructor(init?: Partial<VendorMasterReqDto>) {
        Object.assign(this, init);
    }
}
