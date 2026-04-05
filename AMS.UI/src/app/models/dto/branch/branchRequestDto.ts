export class BranchRequestDto {
    id: number;
    name: string;
    code: string;
    regionId: number;
    stateId: number;

    constructor(id: number = 0, name: string = '', code: string = '', regionId: number = 0, stateId: number = 0) {
        this.id = id;
        this.name = name;
        this.code = code;
        this.regionId = regionId;
        this.stateId = stateId;
    }
}