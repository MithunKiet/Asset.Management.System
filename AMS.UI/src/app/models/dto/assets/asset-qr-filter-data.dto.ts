export class AssetQrFilterData {


    id: number;
    name: string;
    code: string;
    assetId: number;
    DepartmentId: number;
    displayOrder: number;
    constructor(init?: Partial<AssetQrFilterData>) {
        Object.assign(this, init);
    }


}
