export interface IGatePassInventoryDto {
  model: string;                  // Returnable / Non-Returnable
  purchaseDate: Date | null;      // Date object (from MatDatepicker)
  vendorname: string;               // Selected Vendor name
  vendoraddress: string;               // Selected Vendor address
  through: string;                // Hand / Courier / Other
  purpose: string;                // Repair / Disposal / WFH / etc.
  userId: number;                 // Selected Employee ID
  fromlocationId: number;                 // Selected Employee ID
    tolocationId: number;  
  // employeeCode: string;           // selectedUserObj.employeeCode
  // workdayId: string;              // selectedUserObj.workdayId
  // employeeName: string;           // fname + lname
  remark: string;           // remark
  pickupBy: string;
  pickupContactNo: number;
  returnableDate: Date | null;
  selectedAssets: ISelectedGatePassAsset[];
  id:number;
}

export interface ISelectedGatePassAsset {
  assetInventoryId: number;
  adminAssetCode: string;
  serialNumber: string;
  asset:string;
  assetType:string;
  model:string;
  originalValue: number | null;
}
