export interface Category {
  id: number;
  name: string;
  code: string;
  depreciationRate: number;
  lifespanInYears: number;
  isActive: boolean;
  displayOrder: number;
  createdDate: string; // ISO date string

}
