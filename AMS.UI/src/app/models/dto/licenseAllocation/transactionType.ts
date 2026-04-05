export interface ITransactionType {
    id: number;
    name: string;
    isDeleted: boolean;
    // These properties were marked with [JsonIgnore], so include them only if needed
    isActive?: boolean;
    displayOrder?: number;
    createdBy?: number | null;
  }