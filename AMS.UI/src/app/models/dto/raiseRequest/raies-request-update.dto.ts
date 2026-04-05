import { RaiesRequest } from "./raies-request.dto";
export class RaiseRequestUpdate {
    id: number;
    statusId: number | 0;
    remarks: string;
    RaiesRequestDetails: RaiesRequest[];
    constructor(init?: Partial<RaiseRequestUpdate>) {
        Object.assign(this, init);
    }
}
