export interface Benefit {
  id: string;
  programCode: string;
  programName: string;
  pageType: string;
  category: string;
  governmentAgency: string | null;
  populationServed: string | null;
  ageGroup: string | null;
  description: string | null;
  briefExcerpt: string | null;
  headsUp: string | null;
  eligibility: string | null;
  howToApplySummary: string | null;
  howToApplyOnline: string | null;
  onlineApplicationUrl: string | null;
  howToApplyInPerson: string | null;
  officeLocationsUrl: string | null;
  howToApplyByPhone: string | null;
  requiredDocuments: string | null;
  getHelpOnline: string | null;
  getHelpByPhone: string | null;
  updatedAt: string | null;
}
