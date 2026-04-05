export class RaiesRequest {
    id: number;
    statusId: number | 0;
    itemType: string;  // true for Asset, false for Accessory
    quantity: number;
    remarks: string | null;
    constructor(init?: Partial<RaiesRequest>) {
        Object.assign(this, init);
    }
}
