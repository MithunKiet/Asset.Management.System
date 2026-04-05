export enum OwnerShip {
  HIL = 1,
  NONHIL = 2,
  CFA = 3,
}
export const OwnerShipDisplay: Record<OwnerShip, string> = {
  [OwnerShip.HIL]: "HIL",
  [OwnerShip.NONHIL]: "NHIL",
  [OwnerShip.CFA]: "CFA"
};