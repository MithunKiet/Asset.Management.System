export class MoveToAssetInventoryDto {
  constructor(
    public detailId: number = 0,
    public brandId: number = 0,
    public assetId: number = 0,
    public modelId: number = 0,
    public serialNumber: string = '',
    public purchaseDate: string = '',
    public endOflifeDate: Date | null = null,
    public originalValue: number | null = null,
    public warranty: number = 0,
    public quantity: number = 1,

  ) { }
}
 