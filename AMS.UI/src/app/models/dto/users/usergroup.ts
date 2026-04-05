export class UserGroupDto{
id: number;
groupName:string;

  constructor (id: number = 0,groupName:string =''){
     this.id = id;
     this.groupName=groupName;

  }
}