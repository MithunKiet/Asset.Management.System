export class AssetBrandRequestDto {
  assetId: number;
  brandId: number;
  

  constructor(assetId: number = 0, brandId: number = 0) {
    this.assetId = assetId;
    this.brandId = brandId;
     
  }
}
