export interface RaiesRequestDetailView {
    id: number;
    raiesRequestHeaderId: number;
    type: number; // 1 = Asset, 0 = Accessory
    typeName: string;
    assetAccessoryId: number;
    assetAccessory: string;
    assetAccessoryCode: string;
    quantity: number;
    remarks: string | null;
    isActive: boolean;
}
