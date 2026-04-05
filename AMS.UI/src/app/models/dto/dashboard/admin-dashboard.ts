export class AdmindashboardDto {
    id: number;
    name: string;
    code: string;
    organsationId: number;
    departmentId: number;
    totalStockAll: number;
    totalStock: number;
    totalAccessoriesAll: number;
    allocatedStockAll: number;
    allocatedStock: number;
    inStockAll: number;
    inStock: number;
    totalSoftwareAll: number;
    totalSoftware: number;
    inUseSoftwareAll: number;
    inUseSoftware: number;
    expirSoftwareAll: number;
    expirSoftware: number;
    totalUserAll: number;
    totalUser: number;
    currentMonthNewStock: number;
    lastMonthNewStock: number;

    constructor(id: number = 0, name: string = '', code: string = '', organsationId: number = 0, departmentId: number = 0,
        totalStockAll: number = 0,
        totalStock: number = 0,
        totalAccessoriesAll: number = 0,
        allocatedStockAll: number = 0,
        allocatedStock: number = 0,
        inStockAll: number = 0,
        inStock: number = 0,
        totalSoftwareAll: number = 0,
        totalSoftware: number = 0,
        inUseSoftwareAll: number = 0,
        inUseSoftware: number = 0,
        expirSoftwareAll: number = 0,
        expirSoftware: number = 0,
        totalUserAll: number = 0,
        totalUser: number = 0,
        currentMonthNewStock: number = 0,
        lastMonthNewStock: number = 0
    ) {
        this.id = id;
        this.name = name;
        this.code = code;
        this.organsationId = organsationId;
        this.departmentId = departmentId;
        this.totalStockAll = totalStockAll;
        this.totalStock = totalStock;
        this.totalAccessoriesAll = totalAccessoriesAll;
        this.allocatedStockAll = allocatedStockAll;
        this.allocatedStock = allocatedStock;
        this.inStockAll = inStockAll;
        this.inStock = inStock;
        this.totalSoftwareAll = totalSoftwareAll;
        this.totalSoftware = totalSoftware;
        this.inUseSoftwareAll = inUseSoftwareAll;
        this.inUseSoftware = inUseSoftware;
        this.expirSoftwareAll = expirSoftwareAll;
        this.expirSoftware = expirSoftware;
        this.totalUserAll = totalUserAll;
        this.totalUser = totalUser;
        this.currentMonthNewStock = currentMonthNewStock;
        this.lastMonthNewStock = lastMonthNewStock;
    }
}