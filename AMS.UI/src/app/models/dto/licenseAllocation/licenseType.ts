export interface ILicenceType {
    id: number;
    name: string;
    // softwareCode?: string; // Uncomment if needed
    isDeleted: boolean;
    
    // These properties were marked with [JsonIgnore], so include them only if needed
    isActive?: boolean;
    displayOrder?: number;
    createdBy?: number | null;
  }
  