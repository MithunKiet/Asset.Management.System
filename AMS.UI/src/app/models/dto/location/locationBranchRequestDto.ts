export class LocationBranchRequestDto {
    
    locationId:number;
    branchId:number;
  
     constructor(locationId:number =0,branchId:number =0)
     {
      this.locationId=locationId;
      this.branchId=branchId;
     }
}