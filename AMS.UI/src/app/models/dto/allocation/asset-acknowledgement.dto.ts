export class AssetAcknowledgement {
    userAssetTransactionId!: number;
    assetInventoryId!: number;
    targetUserId!: string;
    constructor(init?: Partial<AssetAcknowledgement>) {
        Object.assign(this, init);
    }
}
