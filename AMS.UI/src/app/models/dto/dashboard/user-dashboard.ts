export interface UserDashboardSummary {
  summary: Summary;
  laptops: Laptop[];
  accessories: Accessory[];
  datacards: Datacard[];
  softwares: Software[];
}

export interface Summary {
  totalAssets: number;
  totalAccessories: number;
  totalDatacards: number;
  totalSoftware: number;
}

export interface Laptop {
  asset: string;
  model: string;
  serialNumber: string;
  allocatedDate: string;
  assetType: string;
}

export interface Accessory {
  accessory: string;
  serialNumber: string;
  assignedDate: string;
  model: string;
}

export interface Datacard {
  datacardNumber: string;
  simNumber: string;
  dateOfIssue: string;
  connectionType: string;
}

export interface Software {
  softwareName: string;
  invoiceNumber: string;
  allocatedDate: string;
}
