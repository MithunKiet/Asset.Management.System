export class UserLicenceRequestDto {
    id: number;
    transactionType: string ;
    organizationName: string;
    departmentName: string;
    transactionTimeStamp: string; // ISO date string, consider converting to Date object if needed
    remark: string;
    systemCode: string;
    sapCode: string;
    adminAssetCode: string;
    departmentAssetCode: string;
    licenceNumber: string;
    licenceInventoryId:number;
    userName: string ;
    firstName: string ;
    lastName: string ;
    purchaseDate: string; // ISO date string
    expireDate: string;   // ISO date string
    invoiceDate: string;  // ISO date string
    isActive: boolean;
    returnDone:number;
    isReturn:number;
    licenceId:number;
   
  
      constructor(data?: Partial<UserLicenceRequestDto>) {
          if (data) {
              Object.assign(this, data);
          }
      }
  }