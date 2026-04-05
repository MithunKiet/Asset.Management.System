export class GatePassListDto {

  gatePassId: number;
  gatePassNumber: string;
  model: string;
  purchaseDate: string | null;
  vendorName: string;
  vendorAddress: string;
  remark: string;
  purpose: string;
  through: string;
  pickupBy: string;
  fromlocationId:number;
  tolocationId:number;
  pickupContactNo: number;
  returnableDate: string | null;
  createdDate: string;
  currentStatus: string;
  assetCount: number;
  isActive: number;

  constructor(
    gatePassId: number = 0,
    gatePassNumber: string = '',
    model: string = '',
    purchaseDate: string | null = null,
    vendorName: string = '',
    vendorAddress: string = '',
    remark: string = '',
    purpose: string = '',
    through: string = '',
    pickupBy: string = '',
    pickupContactNo: number = 0,
    fromlocationId: number = 0,
    tolocationId: number = 0,
    returnableDate: string | null = null,
    createdDate: string = '',
    currentStatus: string = '',
    assetCount: number = 0,
    isActive: number = 1
  ) {
    this.gatePassId = gatePassId;
    this.gatePassNumber = gatePassNumber;
    this.model = model;
    this.purchaseDate = purchaseDate;
    this.vendorName = vendorName;
    this.vendorAddress = vendorAddress;
    this.remark = remark;
    this.purpose = purpose;
    this.through = through;
    this.pickupBy = pickupBy;
    this.pickupContactNo = pickupContactNo;
    this.fromlocationId = fromlocationId;
    this.tolocationId = tolocationId;
    this.returnableDate = returnableDate;
    this.createdDate = createdDate;
    this.currentStatus = currentStatus;
    this.assetCount = assetCount;
    this.isActive = isActive;
  }
}
