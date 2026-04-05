export interface ReturnItem {
    type: number;
    transactionId: number;
    Id: number;
    stockCategoryId: number;
    conditionId: number;
    remarks?: string;
    returnedOn: Date;
    assetStatusId:number;
}
