export interface ILicenseAllocationView {
    id: number;
    systemCode: string;
    sapCode: string;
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


}