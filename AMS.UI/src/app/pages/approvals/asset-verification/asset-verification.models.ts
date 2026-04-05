export interface VerificationCycle {
  id: number;
  cycleCode: string;
  cycleMonth: string;
  openDate: string;
  dueDate: string;
  status: number;
  remarks: string;
}

export interface VerificationAsset {
  assetInventoryId: number;
  verificationCycleId: number;
  departmentAssetCode: string;
  assetName: string;
  serialNumber: string;
  branchName: string;
  locationName: string;
  verificationStatus: number;
  decisionStatus: string;
  remarks: string;
  damageImagePath: string;
  bcmSubmittedAt?: string;
  bmActionAt?: string;
  selected?: boolean;
}

export interface VerificationDashboard {
  verificationCycleId: number;
  cycleCode: string;
  role: string;
  totalAssets: number;
  pendingCount: number;
  submittedCount: number;
  approvedCount: number;
  rejectedCount: number;
  finalApprovedCount: number;
  finalRejectedCount: number;
}

export interface ApiEnvelope<T> {
  isSucceeded: boolean;
  message: string;
  data: T;
}
