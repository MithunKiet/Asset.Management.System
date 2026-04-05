export class CategoryRequestDto {
    id: number;
    name: string;
    code: string;
    depreciationRate: number;
    lifespanInYears: number;
  
    constructor(
      id: number = 0,
      name: string = '',
      code: string = '',
      depreciationRate: number = 0,
      lifespanInYears: number = 0
    ) {
      this.id = id;
      this.name = name;
      this.code = code;
      this.depreciationRate = depreciationRate;
      this.lifespanInYears = lifespanInYears;
    }
}