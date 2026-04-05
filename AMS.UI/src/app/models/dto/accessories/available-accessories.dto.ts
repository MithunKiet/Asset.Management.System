export interface AvailableAccessories {
    id: number;
    accessory: string | null; // Nullable string
    serialNumber: string | null;
    availableQuantity: number|0;
}
