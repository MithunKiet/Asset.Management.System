export class AssetAllocationRequestDto {
    id: number = 0;
    assetId: number = 0;
    userId: string = '';
    assignedDate: string = new Date().toISOString().split('T')[0];
    isDataCardEligible: number = -1;
    previousSerialNumber: string = '';
    justificationCriteriaId: number = 0;
    assetAgeId: number = 0;
    remarks: string = '';
    hasAcknowledgement: boolean = false;
    accessoriesIds: number[] = [];
    softwareIds: number[] = [];
    constructor(init?: Partial<AssetAllocationRequestDto>) {
        Object.assign(this, init);
    }
}
