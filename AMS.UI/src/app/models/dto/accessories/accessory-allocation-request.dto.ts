export class AccessoryAllocationRequest {
    userId!: number; // Required
    assignedDate: string; // Optional, default to current date
    remarks?: string;
    accessoryMappings: { accessoryId: number; assetInventoryId: number }[] = [];
    constructor(init?: Partial<AccessoryAllocationRequest>) {
        Object.assign(this, init);
    }
}
