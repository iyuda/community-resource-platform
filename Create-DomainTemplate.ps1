$templatePath = "codegen\templates\Domain\Entity.cs.template"

New-Item -ItemType Directory -Path (Split-Path $templatePath) -Force |
    Out-Null

@"
namespace {{DOMAIN_NAMESPACE}};

public class {{ENTITY}}
{
{{DOMAIN_PROPERTIES}}

    private {{ENTITY}}()
    {
    }

{{CONSTRUCTOR}}

{{UPDATE_METHOD}}

{{SOFT_DELETE_METHOD}}
}
"@ | Set-Content -Path $templatePath -Encoding UTF8

Write-Host "Created $templatePath" -ForegroundColor Green
