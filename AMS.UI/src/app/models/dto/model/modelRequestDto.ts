export class ModelRequestDto {
  id: number;
  model: string;
  assetId: number;
  brandId: number;

  constructor(
    id: number = 0,
    model: string = '',
    assetId: number = 0,
    brandId: number = 0
  ) {
    this.id = id;
    this.model = model;
    this.assetId = assetId;
    this.brandId = brandId;
  }
}
