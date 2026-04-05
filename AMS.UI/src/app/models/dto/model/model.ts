export interface IModel {
  id: number;
  model: string;
  assetId: number;
  assetName: string;
  brandId: number;
  brandName: string;
  isActive: boolean;
  displayOrder: number;
  createdDate: string; // ISO string for date
}
