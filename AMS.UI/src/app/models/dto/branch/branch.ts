export interface IBranch{
    id: number;
    name: string;
    code: string;
    isActive: boolean;
    displayOrder: number;

    regionId: number;
    region: string;
    stateId: number;
    state: string;
    createdDate: string; // ISO date string
   
}