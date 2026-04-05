
export class DesignationDepartmentRequestDto {
    
    designationId:number;
    departmentId:number;
  
     constructor(designationId:number =0,departmentId:number =0)
     {
      this.designationId=designationId;
      this.departmentId=departmentId;
     }
}