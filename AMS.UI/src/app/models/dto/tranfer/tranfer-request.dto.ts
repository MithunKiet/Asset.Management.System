

import { SelectSoftware } from "../softwareInventories/select-software-dto";


import { SelectDatacard } from "./select-datacard.dto";
import { SelectesAssetAccessory } from "./selectes-asset-accessory.dto";

export class TranferRequest {
    fromUserId: number;
    toUserId: number;
    transferDate: string;
    transferRemark: string;
    selectedAssetAccessories: SelectesAssetAccessory[];
    selectedDatacard: SelectDatacard[];


    selectedSoftware: SelectSoftware[];

  }

