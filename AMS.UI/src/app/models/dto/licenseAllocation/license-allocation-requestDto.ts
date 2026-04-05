import { SelectesAssetAccessory } from "../tranfer/selectes-asset-accessory.dto";

export class LicenseAllocationRequestDto {
  softwareId: number = 0;
  softwarename: string = '';
    userId: number = 0;
    assignedDate: Date = new Date();
    remarks: string = '';
    selectedAssetAccessories: SelectesAssetAccessory[];
    constructor(init?: Partial<LicenseAllocationRequestDto>) {
        Object.assign(this, init);
    }
}