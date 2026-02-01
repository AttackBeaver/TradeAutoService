Write-Host "=== Тестирование Domain проекта ===" -ForegroundColor Cyan

# Сборка проекта
Write-Host "1. Компиляция Domain проекта..." -ForegroundColor Yellow
dotnet build src\TradeAutoService.Domain\TradeAutoService.Domain.csproj --no-restore

# Проверка созданных файлов
Write-Host "`n2. Проверка структуры файлов..." -ForegroundColor Yellow
$expectedFiles = @(
    "Entities\Common\BaseEntity.cs",
    "Entities\Company\Company.cs",
    "Entities\TradeAutomaton\TradeAutomaton.cs",
    "Entities\User\User.cs",
    "Entities\Maintenance\MaintenanceRequest.cs",
    "Enums\AutomatonStatus.cs",
    "Enums\UserRole.cs",
    "Interfaces\Repository\IRepository.cs",
    "Exceptions\DomainException.cs"
)

foreach ($file in $expectedFiles) {
    $path = "src\TradeAutoService.Domain\$file"
    if (Test-Path $path) {
        Write-Host "  ✅ $file" -ForegroundColor Green
    } else {
        Write-Host "  ❌ $file" -ForegroundColor Red
    }
}

# Проверка пространств имен
Write-Host "`n3. Проверка пространств имен..." -ForegroundColor Yellow
Get-ChildItem -Path "src\TradeAutoService.Domain" -Recurse -Filter *.cs | 
    Select-Object -First 5 | 
    ForEach-Object {
        $content = Get-Content $_.FullName -TotalCount 3
        Write-Host "  $($_.Name): $($content | Where-Object { $_ -match 'namespace' })"
    }

Write-Host "`n=== Проверка завершена ===" -ForegroundColor Cyan
