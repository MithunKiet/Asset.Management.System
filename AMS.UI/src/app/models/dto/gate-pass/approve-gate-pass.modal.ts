export interface ApproveGatePassRequest {
  gatePassId: number;
  remark: string;
  action: string;       // Approved / Rejected
}

export interface ApproveGatePassResponse {
  isSucceeded: boolean;
  message: string;
}
