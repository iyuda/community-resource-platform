export enum ResourceCategory {
  Food = 1,
  Clothing = 2,
  Employment = 3,
  Housing = 4,
  Utilities = 5,
  LegalAid = 6,
  Healthcare = 7,
  Education = 8,
  Transportation = 9,
  Other = 10
}

export type ResourceCategoryName = keyof typeof ResourceCategory;
