param(
    [switch]$SimulateBug,
    [switch]$DryRun,
    [switch]$Rebuild
)

$ErrorActionPreference = "Stop"

# Ensure Node.js trusts the Windows Certificate Store (fixes corporate proxy TLS errors)
$env:NODE_OPTIONS = "--use-system-ca"

if (-not $DryRun -and [string]::IsNullOrWhiteSpace($env:PERCY_TOKEN)) {
    Write-Host "PERCY_TOKEN is not set in this terminal." -ForegroundColor Yellow
    Write-Host 'Set it first with:  $env:PERCY_TOKEN = "web_your_token_here"' -ForegroundColor Cyan
    Write-Host 'Or run a local check with:  .\UAT_Percy.VisualTests\run-percy.ps1 -DryRun' -ForegroundColor Cyan
    exit 1
}

$projectPath = Join-Path $PSScriptRoot "UAT_Percy.VisualTests.csproj"
$configPath  = Join-Path $PSScriptRoot ".percy.yml"

if ($Rebuild) {
    dotnet build $projectPath --no-restore
}

$percyArgs = @("--yes", "@percy/cli", "exec", "--config", $configPath)
if ($DryRun) {
    $percyArgs += "--dry-run"
}
$percyArgs += @("--", "dotnet", "test", $projectPath, "--no-build")

$previousSimulate = $env:SIMULATE_VISUAL_CHANGE
try {
    if ($SimulateBug) {
        Write-Host "Running Percy WITH simulated visual bugs..." -ForegroundColor Magenta
        $env:SIMULATE_VISUAL_CHANGE = "true"
    } else {
        Remove-Item Env:SIMULATE_VISUAL_CHANGE -ErrorAction SilentlyContinue
    }

    & npx @percyArgs
}
finally {
    if ($null -eq $previousSimulate) {
        Remove-Item Env:SIMULATE_VISUAL_CHANGE -ErrorAction SilentlyContinue
    } else {
        $env:SIMULATE_VISUAL_CHANGE = $previousSimulate
    }
}

