# RansomGuard Safe Ransomware Simulator (Test Script)
# Used for graduation project demonstration to trigger the Canary tripwire

Write-Host "==========================================================" -ForegroundColor Red
Write-Host " [SIMULATION] Launching Benign Ransomware Behavior Test..." -ForegroundColor Yellow
Write-Host "==========================================================" -ForegroundColor Red

$canaryDir = "C:\RansomGuard_Canary"
if (-not (Test-Path $canaryDir)) {
    Write-Host "Canary directory not found yet. Make sure RansomGuard Agent is running first." -ForegroundColor Red
    exit
}

$targetFile = Join-Path $canaryDir "q4_financial_statement_2026.xlsx"

Write-Host "1. Attacking Honey-Token file: $targetFile" -ForegroundColor Cyan
Write-Host "2. Simulating High-Entropy Encryption Pattern (Random Bytes)..." -ForegroundColor Cyan

# Generate 4KB of random high-entropy bytes (simulating AES/RSA encryption block)
$bytes = New-Object Byte[] 4096
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($bytes)

# Overwrite canary file with high entropy data
[System.IO.File]::WriteAllBytes($targetFile, $bytes)

Write-Host "3. Simulating Ransomware Extension Rename (.locked)..." -ForegroundColor Cyan
Rename-Item -Path $targetFile -NewName "q4_financial_statement_2026.xlsx.locked" -Force -ErrorAction SilentlyContinue

Write-Host "==========================================================" -ForegroundColor Green
Write-Host " [TEST COMPLETE] Watch RansomGuard Agent & Dashboard now!" -ForegroundColor Green
Write-Host "==========================================================" -ForegroundColor Green
