export class DatacardAllocationRequestDto {
    datacardId: number = 0;
    userId: string = '';
    assignedDate: Date = new Date();
    remarks: string = '';
    account:string='';
    constructor(init?: Partial<DatacardAllocationRequestDto>) {
        Object.assign(this, init);
    }
}
