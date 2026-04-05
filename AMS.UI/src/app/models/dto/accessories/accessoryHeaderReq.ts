import { AccessoryDetailReq } from "./accessoryDetailReq";

export class AccessoryHeaderReq {
    id: number = 0;
    vendorId: number = 0;
    invoiceNumber: string = '';
    invoiceDate: string = '';
    remark: string = '';
    details: AccessoryDetailReq[] = [];
    constructor(init?: Partial<AccessoryHeaderReq>) {
        Object.assign(this, init);
    }
}



