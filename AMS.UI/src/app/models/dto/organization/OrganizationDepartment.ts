export interface OrganizationDepartment {
    organizationId: number;
    organizationCode: string;
    organizationName: string;
    departmentId: number;
    departmentCode: string;
    departmentName: string;

}

export interface Department_Org {
    id: number;              // Department Id
    name: string;            // Department Name
    code: string;            // Department Code
    createdDate: string;     // Created Date
    displayOrder: number;    // Display Order
    isActive: boolean;       // Active Status
    organizationId: number;  // Organization Id
}
