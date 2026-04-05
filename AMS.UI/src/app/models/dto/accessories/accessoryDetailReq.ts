export class AccessoryDetailReq {
  id: number;
  accessoryId: number;
  brandId: number;
  modelId: number;
  description: string;
  serialNumber: string;
  hsnCode: string;
  qty: number;
  unit: string;
  price: number;
  amount: number;
  constructor(init?: Partial<AccessoryDetailReq>) {
    Object.assign(this, init);
  }

}





