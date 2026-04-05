export class RegionRequestDto {
    id: number;
    code: string;
    name: string;
  
    constructor(id: number = 0, code: string = '', name: string = '') {
      this.id = id;
      this.code = code;
      this.name = name;
    }
}
