
export class WarehousePayload {
 
    id: number = 0;
    name: string = '';
    code: string = '';
    plantCode?: string; // Optional field
    fixSpace?: string;
    regionId: number = 0;
    class ?: string='0' ;
   
    constructor(init?: Partial<WarehousePayload>) {
        Object.assign(this, init);
    }
 
 
}

