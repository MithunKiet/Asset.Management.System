export class DataCardDto {
  id: number;
  serviceProvider: string;
  datacardNumber: number;
  simNumber: string;
  accountNo: string;
  rental: number;
  connectionType: string;
  dateofIssue: string;
  suspendedDate: string | null;
  isActive: number; 
  IsActiveStatus: String; 
  conditionId: number | 0;

  constructor(
    id: number = 0,
    serviceProvider: string = '',
    datacardNumber: number = 0,
    simNumber: string = '',
    rental: number = 0,
    connectionType: string = '',
    accountNo: string = '',
    dateofIssue: string = '',
    suspendedDate: string | null = null,
    isActive: number = 1 ,
    IsActiveStatus:string='',
    conditionId:number = 0
  ) {
    this.id = id;
    this.serviceProvider = serviceProvider;
    this.datacardNumber = datacardNumber;
    this.simNumber = simNumber;
    this.accountNo = accountNo;
    this.rental = rental;
    this.connectionType = connectionType;
    this.dateofIssue = dateofIssue;
    this.suspendedDate = suspendedDate;
    this.isActive = isActive;
    this.IsActiveStatus = IsActiveStatus;
    this.conditionId = conditionId;
  }
}
