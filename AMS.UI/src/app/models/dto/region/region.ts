export interface Region {
    id: number;
    code: string;
    name: string;
    isActive: boolean;
    displayOrder: number;
    createdBy: string | null;
    createdDate: string; // ISO date string
}
