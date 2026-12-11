import { ResourceCategory, ResourceCategoryName } from './resource-category.model';

export interface Resource {
  id: string;
  name: string;
  description: string;
  category: ResourceCategoryName;
  organizationId: string;
  address: string | null;
  city: string | null;
  state: string | null;
  postalCode: string | null;
  phoneNumber: string | null;
  websiteUrl: string | null;
  isActive: boolean;
}

export interface CreateResourceRequest {
  name: string;
  description: string;
  category: ResourceCategory;
  organizationId: string;
}

export interface UpdateResourceRequest {
  name: string;
  description: string;
  category: ResourceCategory;
  address?: string | null;
  city?: string | null;
  state?: string | null;
  postalCode?: string | null;
  phoneNumber?: string | null;
  websiteUrl?: string | null;
}

export interface ResourceSearchFilters {
  searchTerm?: string;
  category?: ResourceCategoryName;
  city?: string;
  state?: string;
  page?: number;
  pageSize?: number;
}
