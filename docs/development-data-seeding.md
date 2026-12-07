# Development data seeding

The API includes a small, curated Brooklyn demonstration dataset: 9 organizations and 28 resources. It uses fixed IDs so repeated runs are safe. The seeder only inserts rows whose IDs are absent; it does not update or delete existing rows. Organizations are inserted before resources, and relational databases seed inside a transaction.

The development configuration contains `DevelopmentDataSeeding:Enabled: false`. Seeding runs only when both conditions are true:

1. The ASP.NET Core environment is `Development`.
2. `DevelopmentDataSeeding:Enabled` is explicitly set to `true`.

The API never runs migrations automatically. Apply migrations to the intended development database separately before starting the API with seeding enabled.

## Run the seeder

From the repository root in PowerShell:

```powershell
$env:ASPNETCORE_ENVIRONMENT = 'Development'
$env:DevelopmentDataSeeding__Enabled = 'true'
dotnet run --project .\server\CommunityResource.Api\CommunityResource.Api.csproj
```

The API logs the number of organizations and resources inserted during startup. Stop it with `Ctrl+C` after the log appears if you only intended to seed. The environment variable applies only to that PowerShell process; remove it from a persistent shell with:

```powershell
Remove-Item Env:DevelopmentDataSeeding__Enabled
```

Do not set the opt-in in production configuration. The environment guard in API startup prevents the seeder from running outside Development even if the setting is accidentally enabled.

## Dataset and source notes

Descriptions are concise summaries, not copied source text. Brooklyn, NY is used at city/state level; a street address and postal code are included only where the official source identifies the specific organization or program location. Phone numbers and operating hours are omitted. Confirm current eligibility, availability, and locations with each organization before relying on the data for service delivery.

| Seeded organization | Official source and service information used |
|---|---|
| The Campaign Against Hunger | [Food and services](https://www.tcahnyc.org/find-food/) — SuperPantry, SNAP benefits assistance, free tax preparation, and clothing access. |
| Neighbors Together | [Community Café](https://neighborstogether.org/community-cafe), [Empowerment Program](https://neighborstogether.org/empowerment-program), and [Community Action Program](https://neighborstogether.org/community-action-program). The Empowerment Program is described as navigation/advocacy, not as direct housing provision. |
| St. John's Bread & Life | [Digital Choice Pantry](https://www.breadandlife.org/our-services/food-services/digital-choice-food-pantry/), [Grab & Go Meals](https://www.breadandlife.org/our-services/food-services/grab-and-go-meals/), and [Health Services](https://www.breadandlife.org/our-services/case-management-services/health-services/). The clinic is identified as a partner-operated service. |
| Center for Family Life | [Official website](https://centerforfamilylife.org/) — family counseling/preventive services, school-based youth and community programs, and cooperative business development. |
| Boro Park Jewish Community Council | [Programs and services](https://bpjcc.org/pages/services) — HEAP assistance, senior job placement, and therapy/counseling. |
| Council of Peoples Organization | [Emergency food](https://copo.org/emergency-food/), [older-adult services](https://copo.org/older-adult-services/), and [youth empowerment](https://copo.org/youth-empowerment/) — halal food pantry, halal Meals-on-Wheels for older adults, and youth education/enrichment programs. |
| CAMBA | [HomeBase](https://camba.org/programs/homebase/), [Legal Services](https://camba.org/program/legalservices/), and [Community-Based Summer Youth Employment Program](https://camba.org/programs/summer-youth-employment-program/). |
| Brooklyn Legal Services | [Legal Services NYC](https://www.legalservicesnyc.org/) — civil legal assistance, including housing, family/immigration, and workers' rights matters. The requested “South Brooklyn Legal Services” wording is not used as a current organization name in the current official materials; the seed uses the current Brooklyn Legal Services name rather than presenting a legacy name as a separate provider. |
| RiseBoro Community Partnership | [Home-delivered meals](https://riseboro.org/program/home-delivered-meals/), [Youth Center](https://riseboro.org/program/youth-center/), and [Housing](https://riseboro.org/division/housing/) — older-adult meals and nutrition, youth-center education/recreation, and affordable/supportive housing. |

Source pages may change. The sites above were reviewed for this development dataset on December 7, 2026. Re-check the current program descriptions before publishing updated service information.

The Center for Family Life website returned an access-denied response during direct review; its program descriptions were checked against indexed pages from its official domain. Its street-address and contact fields are therefore left blank. Re-verify those program details before using this dataset beyond a portfolio demonstration.
