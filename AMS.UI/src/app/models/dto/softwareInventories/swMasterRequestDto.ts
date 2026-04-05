export class swMasterRequestDto {
    id: number;
    softwareName:string;
   // softwareCode?: string;
   version: number | null = null

    constructor(data?: Partial<swMasterRequestDto>) {
        if (data) {
            Object.assign(this, data);
        }
    }
}