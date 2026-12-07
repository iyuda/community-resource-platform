param(
    [Parameter(Mandatory = $true)]
    [string]$Entity
)

$ErrorActionPreference = "Stop"

$root = $PSScriptRoot
$definitionPath = Join-Path $root "codegen/entities/$Entity.json"
$templateRoot = Join-Path $root "codegen/templates"
$outputRoot = Join-Path $root "codegen/generated/$Entity"

if (-not (Test-Path $definitionPath)) {
    throw "Entity definition not found: $definitionPath"
}

$definition = Get-Content $definitionPath -Raw | ConvertFrom-Json

$entityName = $definition.entity
$baseNamespace = $definition.namespace

# --------------------------------------------------
# Helper functions
# --------------------------------------------------

function Get-Template {
    param([string]$Path)

    $fullPath = Join-Path $templateRoot $Path

    if (-not (Test-Path $fullPath)) {
        throw "Template not found: $fullPath"
    }

    return Get-Content $fullPath -Raw
}

function Write-GeneratedFile {
    param(
        [string]$RelativePath,
        [string]$Content
    )

    $filePath = Join-Path $outputRoot $RelativePath
    $directory = Split-Path $filePath

    New-Item -ItemType Directory -Path $directory -Force |
        Out-Null

    if (Test-Path $filePath) {
        throw "Refusing to overwrite generated file: $filePath"
    }

    Set-Content -Path $filePath -Value $Content -Encoding UTF8

    Write-Host "Generated: $RelativePath" -ForegroundColor Green
}

function Replace-Tokens {
    param(
        [string]$Template,
        [hashtable]$Tokens
    )

    foreach ($key in $Tokens.Keys) {
        $Template = $Template.Replace(
            "{{$key}}",
            [string]$Tokens[$key]
        )
    }

    return $Template
}

function Get-CSharpProperties {
    param(
        [array]$Properties,
        [bool]$IncludeGenerated = $false
    )

    $lines = foreach ($property in $Properties) {
        if ($property.generated -and -not $IncludeGenerated) {
            continue
        }

        $type = $property.type

        if ($property.nullable) {
            $type += "?"
        }

        $initializer = ""

        if ($property.type -eq "string" -and -not $property.nullable) {
            $initializer = " = string.Empty;"
        }

        "    public $type $($property.name) { get; set; }$initializer"
    }

    return $lines -join "`n"
}

# --------------------------------------------------
# Create output folders
# --------------------------------------------------

$folders = @(
    "Domain",
    "DTOs",
    "Interfaces",
    "Repositories",
    "Services",
    "Validators",
    "Tests",
    "Configurations"
)

foreach ($folder in $folders) {
    New-Item -ItemType Directory `
        -Path (Join-Path $outputRoot $folder) `
        -Force | Out-Null
}

# --------------------------------------------------
# Generate DTOs
# --------------------------------------------------

$dtoNamespace = "$baseNamespace.Application.Features.$($entityName)s.DTOs"

$dtoTemplate = Get-Template "DTOs/Dto.cs.template"

$dtoDefinitions = @(
    @{
        ClassName = "${entityName}Dto"
        FileName = "${entityName}Dto.cs"
        Properties = Get-CSharpProperties $definition.properties -IncludeGenerated $true
    },
    @{
        ClassName = "Create${entityName}Request"
        FileName = "Create${entityName}Request.cs"
        Properties = Get-CSharpProperties (
            $definition.properties | Where-Object {
                $_.name -in $definition.constructorProperties
            }
        )
    },
    @{
        ClassName = "Update${entityName}Request"
        FileName = "Update${entityName}Request.cs"
        Properties = Get-CSharpProperties (
            $definition.properties | Where-Object {
                $_.name -in $definition.updateProperties
            }
        )
    }
)

foreach ($dto in $dtoDefinitions) {
    $content = Replace-Tokens $dtoTemplate @{
        NAMESPACE = $dtoNamespace
        CLASS_NAME = $dto.ClassName
        PROPERTIES = $dto.Properties
    }

    Write-GeneratedFile "DTOs/$($dto.FileName)" $content
}

# --------------------------------------------------
# Generate repository interface
# --------------------------------------------------

$interfaceNamespace = "$baseNamespace.Application.Features.$($entityName)s.Interfaces"

$interfaceTemplate = Get-Template "Interfaces/Repository.cs.template"

$content = Replace-Tokens $interfaceTemplate @{
    DOMAIN_NAMESPACE = "$baseNamespace.Domain.Entities"
    INTERFACE_NAMESPACE = $interfaceNamespace
    ENTITY = $entityName
}

Write-GeneratedFile "Interfaces/I${entityName}Repository.cs" $content

# --------------------------------------------------
# Generate repository implementation
# --------------------------------------------------

$repositoryTemplate = Get-Template "Repositories/Repository.cs.template"
$activeFilter = ""

if ($definition.softDelete.enabled) {
    $activeFilter = ".Where(entity => entity.IsActive)"
}
$content = Replace-Tokens $repositoryTemplate @{
    ACTIVE_FILTER = $activeFilter
    INTERFACE_NAMESPACE = $interfaceNamespace
    DOMAIN_NAMESPACE = "$baseNamespace.Domain.Entities"
    DBCONTEXT_NAMESPACE = "$baseNamespace.Infrastructure.Data"
    REPOSITORY_NAMESPACE = "$baseNamespace.Infrastructure.Data.Repositories"
    ENTITY = $entityName
    DBCONTEXT = "ApplicationDbContext"
    DBSET = "${entityName}s"
}

Write-GeneratedFile "Data/Repositories/${entityName}Repository.cs" $content

# --------------------------------------------------
# Generate validator classes
# --------------------------------------------------

$validatorTemplate = Get-Template "Validators/Validator.cs.template"

foreach ($request in @(
    "Create${entityName}Request",
    "Update${entityName}Request"
)) {
    $rules = foreach ($property in $definition.properties) {
        if ($property.name -notin $definition.constructorProperties -and
            $request -like "Create*") {
            continue
        }

        if ($property.name -notin $definition.updateProperties -and
            $request -like "Update*") {
            continue
        }

        if ($property.required) {
            "        RuleFor(x => x.$($property.name)).NotEmpty();"
        }

        if ($property.maxLength) {
            "        RuleFor(x => x.$($property.name)).MaximumLength($($property.maxLength));"
        }
    }

    $validatorName = "${request}Validator"

    $content = Replace-Tokens $validatorTemplate @{
        DTO_NAMESPACE = $dtoNamespace
        VALIDATOR_NAMESPACE = "$baseNamespace.Application.Features.$($entityName)s.Validators"
        VALIDATOR_NAME = $validatorName
        REQUEST_NAME = $request
        VALIDATION_RULES = ($rules -join "`n")
    }

    Write-GeneratedFile "Validators/$validatorName.cs" $content
}

# --------------------------------------------------
# Generate domain entity
# --------------------------------------------------

$domainTemplate = Get-Template "Domain/Entity.cs.template"

$domainProperties = foreach ($property in $definition.properties) {
    if ($property.generated -and $property.name -eq "Id") {
        "    public $($property.type) $($property.name) { get; private set; }"
    }
    elseif ($property.type -eq "string" -and $property.nullable) {
        "    public string? $($property.name) { get; private set; }"
    }
    elseif ($property.type -eq "string") {
        "    public string $($property.name) { get; private set; } = string.Empty;"
    }
    else {
        "    public $($property.type) $($property.name) { get; private set; }"
    }
}

$constructorAssignments = foreach ($name in $definition.constructorProperties) {
    $parameter = $name.Substring(0,1).ToLower() + $name.Substring(1)
    "        $name = $parameter.Trim();"
}

$constructorParameters = foreach ($name in $definition.constructorProperties) {
    $property = $definition.properties |
        Where-Object { $_.name -eq $name } |
        Select-Object -First 1

    "$($property.type) $($name.Substring(0,1).ToLower() + $name.Substring(1))"
}

$constructorValidation = foreach ($name in $definition.constructorProperties) {
    "        if (string.IsNullOrWhiteSpace($($name.Substring(0,1).ToLower() + $name.Substring(1))))`n            throw new ArgumentException(`"$name is required.`");"
}

$constructor = @"
    public $entityName($($constructorParameters -join ", "))
    {
$($constructorValidation -join "`n")
        Id = Guid.NewGuid();
$($constructorAssignments -join "`n")
        IsActive = true;
        CreatedAtUtc = DateTime.UtcNow;
    }
"@

$updateValidation = foreach ($name in $definition.updateProperties) {
    $property = $definition.properties |
        Where-Object { $_.name -eq $name } |
        Select-Object -First 1

    $parameter = $name.Substring(0,1).ToLower() + $name.Substring(1)

    if ($property.required) {
        "        if (string.IsNullOrWhiteSpace($parameter))"
        "            throw new ArgumentException(`"$name is required.`", nameof($parameter));"
    }
}

$updateAssignments = foreach ($name in $definition.updateProperties) {
    $property = $definition.properties |
        Where-Object { $_.name -eq $name } |
        Select-Object -First 1

    $parameter = $name.Substring(0,1).ToLower() + $name.Substring(1)

    if ($property.type -eq "string" -and $property.nullable) {
        "        $name = string.IsNullOrWhiteSpace($parameter) ? null : $parameter.Trim();"
    }
    elseif ($property.type -eq "string") {
        "        $name = $parameter.Trim();"
    }
    else {
        "        $name = $parameter;"
    }
}

$updateParameters = foreach ($name in $definition.updateProperties) {
    $property = $definition.properties |
        Where-Object { $_.name -eq $name } |
        Select-Object -First 1

    $type = $property.type

    if ($property.nullable) {
        $type += "?"
    }

    $parameter = $name.Substring(0,1).ToLower() + $name.Substring(1)

    "$type $parameter"
}

$updateMethod = @"
    public void UpdateDetails($($updateParameters -join ", "))
    {
$($updateValidation -join "`n")
$($updateAssignments -join "`n")
    }
"@
$softDeleteMethod = ""

if ($definition.softDelete.enabled) {
    $methodName = $definition.softDelete.method

    $softDeleteMethod = @"
    public void $methodName()
    {
        IsActive = false;
    }
"@
}

$content = Replace-Tokens $domainTemplate @{
    DOMAIN_NAMESPACE = "$baseNamespace.Domain.Entities"
    ENTITY = $entityName
    DOMAIN_PROPERTIES = ($domainProperties -join "`n")
    CONSTRUCTOR = $constructor
    UPDATE_METHOD = $updateMethod
    SOFT_DELETE_METHOD = $softDeleteMethod
}

Write-GeneratedFile "Domain/$entityName.cs" $content

# --------------------------------------------------
# Generate service
# --------------------------------------------------

$serviceTemplate = Get-Template "Services/Service.cs.template"

# Build constructor arguments from metadata
$constructorArguments = (
    $definition.constructorProperties |
    ForEach-Object { "request.$_" }
) -join ", "

# Build update arguments from metadata
$updateArguments = (
    $definition.updateProperties |
    ForEach-Object { "request.$_" }
) -join ", "

# Build DTO mapping
$mappingAssignments = foreach ($property in $definition.properties) {
    "            $($property.name) = entity.$($property.name),"
}

# Generate CRUD methods
$serviceMethods = @"
    public async Task<${entityName}Dto> CreateAsync(
        Create${entityName}Request request,
        CancellationToken cancellationToken = default)
    {
        var entity = new ${entityName}($constructorArguments);

        await repository.AddAsync(entity, cancellationToken);

        return MapToDto(entity);
    }

    public async Task<${entityName}Dto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var entity = await repository.GetByIdAsync(id, cancellationToken);

        return entity is null ? null : MapToDto(entity);
    }

    public async Task<IReadOnlyList<${entityName}Dto>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var entities = await repository.GetAllAsync(cancellationToken);

        return entities.Select(MapToDto).ToList();
    }

    public async Task<${entityName}Dto?> UpdateAsync(
        Guid id,
        Update${entityName}Request request,
        CancellationToken cancellationToken = default)
    {
        var entity = await repository.GetByIdAsync(id, cancellationToken);

        if (entity is null)
            return null;

        entity.UpdateDetails($updateArguments);

        await repository.UpdateAsync(entity, cancellationToken);

        return MapToDto(entity);
    }
"@

# Generate soft-delete method when enabled
if ($definition.softDelete.enabled) {
    $methodName = $definition.softDelete.method

    $deactivateMethod = @"
    public async Task<bool> DeactivateAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var entity = await repository.GetByIdAsync(id, cancellationToken);

        if (entity is null)
            return false;

        entity.$methodName();

        await repository.UpdateAsync(entity, cancellationToken);

        return true;
    }
"@

    $serviceMethods += "`n$deactivateMethod"
}

# Generate DTO mapping method
$mappingMethod = @"
    private static ${entityName}Dto MapToDto(${entityName} entity)
    {
        return new ${entityName}Dto
        {
$($mappingAssignments -join "`n")
        };
    }
"@

$content = Replace-Tokens $serviceTemplate @{
    DTO_NAMESPACE = $dtoNamespace
    INTERFACE_NAMESPACE = $interfaceNamespace
    DOMAIN_NAMESPACE = "$baseNamespace.Domain.Entities"
    SERVICE_NAMESPACE = "$baseNamespace.Application.Features.$($entityName)s.Services"
    ENTITY = $entityName
    SERVICE_METHODS = $serviceMethods
    MAPPING_METHOD = $mappingMethod
}

Write-GeneratedFile "Services/${entityName}Service.cs" $content

# --------------------------------------------------
# Generate EF Core configuration
# --------------------------------------------------

$configurationTemplate = Get-Template "Configurations/EntityConfiguration.cs.template"

$propertyConfigurations = foreach ($property in $definition.properties) {
    if ($property.name -eq $definition.key.name) {
        continue
    }

    $configuration = "        builder.Property(entity => entity.$($property.name))"

    if ($property.maxLength) {
        $configuration += "`n            .HasMaxLength($($property.maxLength))"
    }

    if ($property.required) {
        $configuration += "`n            .IsRequired()"
    }

    if ($property.maxLength -or $property.required) {
        $configuration += ";"
        $configuration
    }
}

$content = Replace-Tokens $configurationTemplate @{
    DOMAIN_NAMESPACE = "$baseNamespace.Domain.Entities"
    CONFIGURATION_NAMESPACE = "$baseNamespace.Infrastructure.Data.Configurations"
    ENTITY = $entityName
    TABLE_NAME = "${entityName}s"
    PROPERTY_CONFIGURATIONS = ($propertyConfigurations -join "`n")
}

Write-GeneratedFile "Configurations/${entityName}Configuration.cs" $content

# --------------------------------------------------
# Generate entity tests
# --------------------------------------------------

$testTemplate = Get-Template "Tests/EntityTests.cs.template"

$testMethods = @()

# Constructor success test
$constructorTestArguments = foreach ($propertyName in $definition.constructorProperties) {
    $property = $definition.properties |
        Where-Object { $_.name -eq $propertyName }

    if ($property.type -eq "string") {
        "`"Test $propertyName`""
    }
    else {
        "default"
    }
}

$constructorArgumentsText = $constructorTestArguments -join ", "

$testMethods += @"
    [Fact]
    public void Constructor_WithValidValues_CreatesEntity()
    {
        var entity = new $entityName($constructorArgumentsText);

        Assert.NotEqual(Guid.Empty, entity.Id);
        Assert.True(entity.IsActive);
"@

foreach ($propertyName in $definition.constructorProperties) {
    $testMethods += "        Assert.Equal(`"Test $propertyName`", entity.$propertyName);"
}

$testMethods += @"
    }

"@

# Constructor required-field tests
foreach ($propertyName in $definition.constructorProperties) {
    $property = $definition.properties |
        Where-Object { $_.name -eq $propertyName }

    if ($property.required -and $property.type -eq "string") {
        $arguments = foreach ($argumentName in $definition.constructorProperties) {
            if ($argumentName -eq $propertyName) {
                '""'
            }
            else {
                "`"Test $argumentName`""
            }
        }

        $argumentsText = $arguments -join ", "

        $testMethods += @"
    [Fact]
    public void Constructor_WithEmpty$($propertyName)_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() =>
	{
	    _ = new $entityName($argumentsText);
	});
    }

"@
    }
}

# UpdateDetails tests
if ($definition.updateProperties.Count -gt 0) {

    $updateTestArguments = foreach ($propertyName in $definition.updateProperties) {
        $property = $definition.properties |
            Where-Object { $_.name -eq $propertyName }

        if ($property.type -eq "string") {
            "`"Updated $propertyName`""
        }
        elseif ($property.nullable) {
            "null"
        }
        else {
            "default"
        }
    }

    $updateArgumentsText = $updateTestArguments -join ", "

    $constructorArgumentsText = $constructorTestArguments -join ", "

    $testMethods += @"
    [Fact]
    public void UpdateDetails_WithValidValues_UpdatesProperties()
    {
        var entity = new $entityName($constructorArgumentsText);

        entity.UpdateDetails($updateArgumentsText);

"@

    foreach ($propertyName in $definition.updateProperties) {
        $testMethods += "        Assert.Equal(`"Updated $propertyName`", entity.$propertyName);"
    }

    $testMethods += @"
    }

"@

    # Required-field update tests
    foreach ($propertyName in $definition.updateProperties) {
        $property = $definition.properties |
            Where-Object { $_.name -eq $propertyName }

        if ($property.required -and $property.type -eq "string") {
            $arguments = foreach ($argumentName in $definition.updateProperties) {
                if ($argumentName -eq $propertyName) {
                    '""'
                }
                else {
                    "`"Updated $argumentName`""
                }
            }

            $argumentsText = $arguments -join ", "

            $testMethods += @"
    [Fact]
    public void UpdateDetails_WithEmpty$($propertyName)_ThrowsArgumentException()
    {
        var entity = new $entityName($constructorArgumentsText);

	Assert.Throws<ArgumentException>(() =>
	{
    		entity.UpdateDetails($argumentsText);
	});
    }

"@
        }
    }
}

# Soft-delete test
if ($definition.softDelete.enabled) {
    $methodName = $definition.softDelete.method

    $testMethods += @"
    [Fact]
    public void ${methodName}_SetsIsActiveToFalse()
    {
        var entity = new $entityName($constructorArgumentsText);

        entity.$methodName();

        Assert.False(entity.IsActive);
    }

"@
}
$content = Replace-Tokens $testTemplate @{
    DOMAIN_NAMESPACE = "$baseNamespace.Domain.Entities"
    TEST_NAMESPACE = "$baseNamespace.Domain.Tests.Entities"
    ENTITY = $entityName
    TEST_METHODS = ($testMethods -join "`n")
}

Write-GeneratedFile "Tests/${entityName}Tests.cs" $content
Write-Host ""
Write-Host "Generation completed for $entityName." -ForegroundColor Green
Write-Host "Output: $outputRoot"



