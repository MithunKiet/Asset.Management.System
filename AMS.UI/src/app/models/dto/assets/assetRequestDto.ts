export class AssetRequestDto {
    id: number;
    name: string;
    code: string;
    typeId: number;
    categoryId: number;
    organizationId: number;
    departmentId: number;
    assetCategoryId:number;
  
    constructor(
      id: number = 0,
      name: string = '',
      code: string = '',
      typeId: number = 0,
      categoryId: number = 0,
      organizationId: number = 0,
      departmentId: number = 0,
      assetCategoryId: number = 0,
    ) {
      this.id = id;
      this.name = name;
      this.code = code;
      this.typeId = typeId;
      this.categoryId = categoryId;
      this.organizationId = organizationId;
      this.departmentId = departmentId;
      this.assetCategoryId = assetCategoryId;
    }
  }
  