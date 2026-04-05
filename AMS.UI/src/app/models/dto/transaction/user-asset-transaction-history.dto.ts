export interface UserAssetTransactionHistory {
    id: number;
    assetInventoryId: number;
    transactionTypeId: number;
    transactionType: string;
    statusId: number;
    transferredToUserId?: number | null;
    userId: number;
    userName: string;
    transactionTimestamp: string; // ISO date string
    returnConditionId?: number | null;
    returnCondition: string;
}
