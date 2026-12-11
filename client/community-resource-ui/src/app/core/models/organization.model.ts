export interface Organization {
  id: string;
  name: string;
  description: string;
  websiteUrl: string | null;
  phoneNumber: string | null;
  address: string | null;
  city: string | null;
  state: string | null;
  postalCode: string | null;
  isActive: boolean;
  createdAtUtc: string;
}

export interface CreateOrganizationRequest {
  name: string;
  description: string;
}

export interface UpdateOrganizationRequest {
  name: string;
  description: string;
  websiteUrl?: string | null;
  phoneNumber?: string | null;
  address?: string | null;
  city?: string | null;
  state?: string | null;
  postalCode?: string | null;
}
