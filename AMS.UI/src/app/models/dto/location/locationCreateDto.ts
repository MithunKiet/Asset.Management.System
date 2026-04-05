export class LocationCreateDto {
    branchId: number;
    location: string;
    constructor(branchId: number = 0, location: string = '') {
        this.branchId = branchId;
        this.location = location;
    }
}