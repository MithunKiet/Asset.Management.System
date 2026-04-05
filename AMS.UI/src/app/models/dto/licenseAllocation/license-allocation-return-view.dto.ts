export interface SoftwareLicenseReturnView {
    id: number;
    selected: boolean | false;
    systemCode: string;
    sapCode: string;
    softwareTransId: number;
    adminAssetCode: string;
    departmentAssetCode: string;
    licenceNumber: string;
    quantity: number;
    purchaseDate: string; // or Date if you parse it
    invoiceDate: string;
    vendorName: string;
    expireDate: string;
    price: number;
    oasCode: string;
    docPath: string;
    isAssigned: boolean;
    departmentId: number;
    organizationId: number;
    remark: string;
    departmentName: string;
    serialNumber: string;
    organizationName: string;
    statusId: number;
    isActive: boolean;
    softwareModelId: number;
    licenceType: number;
    toDate: string;
    fromDate: string;
    cost: string;
    invoiceNumber: string;
    licenseKey: string;
    softwareName: string;
    returnedDate:string;
      conditionId: number | null;
    assetCondition: string;
    returnDate?: string;
}