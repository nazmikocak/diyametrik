# Writes the live settings from the environment variables that the workflow fills with the secrets.
param(
    [Parameter(Mandatory)] [string] $Path,
    [Parameter(Mandatory)] [string] $BaseUrl
)

$ErrorActionPreference = 'Stop'

$names = 'DB_CONNECTION', 'ADMIN_EMAIL', 'ADMIN_PASSWORD', 'VISITOR_HASH_KEY', 'LLM_API_KEY', 'AUTOMAPPER_LICENSE_KEY'

$values = @{}
foreach ($name in $names) {
    $values[$name] = "$([Environment]::GetEnvironmentVariable($name))".Trim()
}

$missing = $names | Where-Object { -not $values[$_] }
if ($missing) {
    throw "These secrets are missing: $($missing -join ', ')"
}

$settings = [ordered]@{
    ConnectionStrings  = @{ DatabaseConnection = $values.DB_CONNECTION }
    AutoMapperSettings = @{ LicenseKey = $values.AUTOMAPPER_LICENSE_KEY }
    AppSettings        = @{ BaseUrl = $BaseUrl.TrimEnd('/') }
    AdminSettings      = [ordered]@{
        Email    = $values.ADMIN_EMAIL
        Password = $values.ADMIN_PASSWORD
    }
    SecuritySettings   = @{ VisitorHashKey = $values.VISITOR_HASH_KEY }
    LlmSettings        = [ordered]@{
        BaseUrl         = 'https://generativelanguage.googleapis.com'
        ApiKey          = $values.LLM_API_KEY
        Models          = @('gemini-3.5-flash-lite', 'gemini-3.1-flash-lite')
        TimeoutSeconds  = 60
        MaxOutputTokens = 4096
    }
}

$settings | ConvertTo-Json -Depth 5 | Set-Content $Path -Encoding utf8
Write-Host "The settings are written to $Path."
