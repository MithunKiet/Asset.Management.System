export class GatePassDetailsRequestDto {
  id: number;
  gatePassHeaderId: number;       // Foreign key to GatePassHeader
  assetInventoryId: string;
  assetsType: number;             // e.g., 1 = Asset, 2 = Accessory
  quantity: number;

  isActive: boolean;
  displayOrder: number;

  createdBy: number;
  createdDate: Date;

  updatedBy: number;
  updatedDate: Date | null;

  isDeleted: boolean;
  deletedBy: number;
  deletedDate: Date | null;

   constructor(data?: Partial<GatePassDetailsRequestDto>) {
        if (data) {
            Object.assign(this, data);
        }
    }
}