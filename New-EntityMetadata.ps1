param(
    [Parameter(Mandatory = $true)]
    [string]$Entity
)

$ErrorActionPreference = "Stop"

$root = $PSScriptRoot
$entityPath = Join-Path $root "server/CommunityResource.Domain/Entities/$Entity.cs"
$metadataDirectory = Join-Path $root "codegen/entities"
$metadataPath = Join-Path $metadataDirectory "$Entity.json"

if (-not (Test-Path $entityPath)) {
    throw "Domain entity not found: $entityPath"
}

$source = Get-Content $entityPath -Raw

# Namespace
$namespaceMatch = [regex]::Match(
    $source,
    '(?m)^namespace\s+([\w.]+)\s*;'
)

if (-not $namespaceMatch.Success) {
    throw "Could not determine entity namespace."
}

$domainNamespace = $namespaceMatch.Groups[1].Value
$baseNamespace = $domainNamespace -replace '\.Domain\.Entities$', ''

# Imported namespaces
$imports = @(
    [regex]::Matches($source, '(?m)^using\s+([\w.]+)\s*;') |
        ForEach-Object { $_.Groups[1].Value }
)

# Properties
$properties = @(
    [regex]::Matches(
        $source,
        '(?m)^\s*public\s+(?<type>[\w.]+)(?<nullable>\?)?\s+(?<name>\w+)\s*\{\s*get;\s*private\s+set;\s*\}'
    ) | ForEach-Object {
        $type = $_.Groups['type'].Value
        $name = $_.Groups['name'].Value
        $nullable = $_.Groups['nullable'].Success

        # Resolve custom types by searching the Domain source tree.
        if ($type -notin @(
            'string', 'bool', 'int', 'long', 'decimal',
            'double', 'float', 'Guid', 'DateTime',
            'DateTimeOffset', 'byte'
        ) -and $type -notmatch '\.') {

            $typeFile = Get-ChildItem (Join-Path $root "server") `
                -Filter "$type.cs" -Recurse -File |
                Select-Object -First 1

            if ($typeFile) {
                $typeSource = Get-Content $typeFile.FullName -Raw
                $typeNamespace = [regex]::Match(
                    $typeSource,
                    '(?m)^namespace\s+([\w.]+)\s*;'
                )

                if ($typeNamespace.Success) {
                    $type = "$($typeNamespace.Groups[1].Value).$type"
                }
            }
        }

        $property = [ordered]@{
            name = $name
            type = $type
            nullable = $nullable
        }

        if ($name -in @('Id', 'IsActive', 'CreatedAtUtc')) {
            $property.generated = $true
        }

        [PSCustomObject]$property
    }
)

if ($properties.Count -eq 0) {
    throw "No public properties found in $entityPath"
}

# Public constructor
$constructorMatch = [regex]::Match(
    $source,
    "public\s+$Entity\s*\((?<parameters>[\s\S]*?)\)\s*\{"
)

if (-not $constructorMatch.Success) {
    throw "Could not find public constructor for $Entity."
}

$constructorProperties = @(
    [regex]::Matches(
        $constructorMatch.Groups['parameters'].Value,
        '(?<type>[\w.?]+)\s+(?<name>\w+)'
    ) | ForEach-Object { $n = $_.Groups['name'].Value; $n.Substring(0,1).ToUpperInvariant() + $n.Substring(1) }
)

# UpdateDetails method
$updateMatch = [regex]::Match(
    $source,
    'public\s+void\s+UpdateDetails\s*\((?<parameters>[\s\S]*?)\)\s*\{'
)

$updateProperties = @()

if ($updateMatch.Success) {
    $updateProperties = @(
        [regex]::Matches(
            $updateMatch.Groups['parameters'].Value,
            '(?<type>[\w.?]+)\s+(?<name>\w+)'
        ) | ForEach-Object { $n = $_.Groups['name'].Value; $n.Substring(0,1).ToUpperInvariant() + $n.Substring(1) }
    )
}

# Required properties:
# Constructor parameters are required.
# Update string parameters validated with IsNullOrWhiteSpace are required.
foreach ($property in $properties) {
    if ($property.name -in $constructorProperties) {
        $property | Add-Member -NotePropertyName required -NotePropertyValue $true
    }
    elseif (
        $property.name -in $updateProperties -and
        $property.type -eq 'string' -and
        $source -match "IsNullOrWhiteSpace\(\s*$(
            $property.name.Substring(0,1).ToLower() +
            $property.name.Substring(1)
        )\s*\)"
    ) {
        $property | Add-Member -NotePropertyName required -NotePropertyValue $true
    }
}

# Preserve manually maintained metadata from an earlier JSON definition.
if (Test-Path $metadataPath) {
    $existing = Get-Content $metadataPath -Raw | ConvertFrom-Json

    foreach ($property in $properties) {
        $oldProperty = $existing.properties |
            Where-Object { $_.name -eq $property.name } |
            Select-Object -First 1

        if ($oldProperty) {
            if ($oldProperty.required) {
                $property | Add-Member -NotePropertyName required `
                    -NotePropertyValue $true -Force
            }

            if ($oldProperty.maxLength) {
                $property | Add-Member -NotePropertyName maxLength `
                    -NotePropertyValue $oldProperty.maxLength -Force
            }
        }
    }
}

# Detect soft-delete method.
$softDeleteMatch = [regex]::Match(
    $source,
    'public\s+void\s+(?<method>\w+)\s*\(\s*\)\s*\{(?<body>[\s\S]*?)\}'
)

$softDelete = @{
    enabled = $false
    method = ''
}

if (
    $softDeleteMatch.Success -and
    $softDeleteMatch.Groups['body'].Value -match 'IsActive\s*=\s*false'
) {
    $softDelete.enabled = $true
    $softDelete.method = $softDeleteMatch.Groups['method'].Value
}

# Assemble metadata.
$definition = [ordered]@{
    entity = $Entity
    namespace = $baseNamespace
    key = @{
        name = 'Id'
        type = 'Guid'
    }
    properties = $properties
    constructorProperties = $constructorProperties
    updateProperties = $updateProperties
    softDelete = $softDelete
}

New-Item -ItemType Directory -Path $metadataDirectory -Force |
    Out-Null

$json = $definition | ConvertTo-Json -Depth 10

Set-Content -Path $metadataPath -Value $json -Encoding UTF8

Write-Host "Generated metadata: $metadataPath" -ForegroundColor Green


