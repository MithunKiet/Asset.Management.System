export class MenuRequestDto {
  
    id:number;
    name:string;
    route:string;
    icon:string;

    constructor(id:number =0,name:string ='',route:string='',icon:string='')
    {
        this.id=id;
        this.name=name;
        this.route=route;
        this.icon =icon;
    }
}