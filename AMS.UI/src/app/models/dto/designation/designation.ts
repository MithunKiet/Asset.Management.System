export interface Designation {
    id: number;
    name: string;
    code: string;
    isActive: boolean;
    displayOrder: number;
    createdBy: string | null;
    createdDate: string;
}