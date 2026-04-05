import { ReturnItem } from "./return-item.dto";

export interface ReturnRequest {
    userId: number;
    returnedItems: ReturnItem[];
}
