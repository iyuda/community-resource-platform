import { ResourceCategory, ResourceCategoryName } from '../../core/models/resource-category.model';

export interface ResourceCategoryOption {
  name: ResourceCategoryName;
  value: ResourceCategory;
}

const categoryNames = Object.keys(ResourceCategory)
  .filter((name): name is ResourceCategoryName => Number.isNaN(Number(name)));

export const RESOURCE_CATEGORY_OPTIONS: readonly ResourceCategoryOption[] =
  categoryNames.map(name => ({
    name,
    value: ResourceCategory[name]
  }));
