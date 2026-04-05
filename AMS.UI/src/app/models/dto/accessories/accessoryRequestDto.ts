export class AccessoryRequestDto {
    id: number;
    name: string;
    constructor(init?: Partial<AccessoryRequestDto>) {
        Object.assign(this, init);
    }
}