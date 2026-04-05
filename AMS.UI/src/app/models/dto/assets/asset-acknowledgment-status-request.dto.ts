export class AssetAcknowledgmentStatusRequest {
    userAssetTransactionId: number;
    serialNumber: string;
    targetUserId: number;
    remarks: string = '';
    status: string;
    constructor(init?: Partial<AssetAcknowledgmentStatusRequest>) {
        Object.assign(this, init);
    }
}
