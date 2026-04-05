export class AssetConfigurationRequest {
    id: number = 0;
    assetInventoryId: number;
    serialNumber: string = '';
    processorId: number = 0;
    ramId: number = 0;
    storageId: number = 0;
    hasDataCard: boolean = false;
    hasLaptopBag: boolean = false;
    hasMouse: boolean = false;
    hasMonitor: boolean = false;
    hasKeyboard: boolean = false;
    hasCharger: boolean = false;
    hasUPS: boolean = false;
    remarks: string = '';
    constructor(init?: Partial<AssetConfigurationRequest>) {
        Object.assign(this, init);
    }
}
