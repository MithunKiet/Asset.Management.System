export class SearchUserDto {
    id: number;
    employeeCode: string;
    workdayId: string;
    firstName: string;
    lastName: string;
    userName: string;
    email: string;
    department: string;
    branch: string;
    location: string;
    designation: string;
    get fullName(): string {
      return `${this.firstName} ${this.lastName}`;
    }
  }
  