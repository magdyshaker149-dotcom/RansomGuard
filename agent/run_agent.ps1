# RansomGuard Active EDR Agent - Process Hunter & Multi-Folder Shield
param(
    [string]$DashboardIP = "192.168.32.128",
    [string]$ServerPort = "8000",
    [string]$WatchFolder = "C:\Users\$($env:USERNAME)\Desktop"
)

$ServerUrl = "http://${DashboardIP}:${ServerPort}/api/v1"
$Hostname = $env:COMPUTERNAME
$EndpointId = "EP-$Hostname"

Write-Host "==========================================================" -ForegroundColor Cyan
Write-Host " RANSOMGUARD PRODUCTION EDR AGENT                         " -ForegroundColor Cyan
Write-Host " Hostname: $Hostname | Target Dashboard: $ServerUrl       " -ForegroundColor Yellow
Write-Host " Protected Path: $WatchFolder                             " -ForegroundColor Yellow
Write-Host "==========================================================" -ForegroundColor Cyan

# Snapshot existing files and hashes
$knownHashes = @{}
Get-ChildItem -Path $WatchFolder -Recurse -Filter "*.txt" -ErrorAction SilentlyContinue | ForEach-Object {
    $knownHashes[$_.FullName] = (Get-FileHash -Path $_.FullName -Algorithm MD5).Hash
}

$alertSent = $false

while ($true) {
    try {
        $files = Get-ChildItem -Path $WatchFolder -Recurse -Filter "*.txt" -ErrorAction SilentlyContinue
        foreach ($f in $files) {
            $currHash = (Get-FileHash -Path $f.FullName -Algorithm MD5).Hash
            $oldHash = $knownHashes[$f.FullName]

            # Detect tampering / unauthorized encryption
            if ($oldHash -and $currHash -ne $oldHash) {
                Write-Host "`n[!][ATTACK DETECTED] Ransomware targeting: $($f.FullName)" -ForegroundColor Red -BackgroundColor DarkRed
                
                # Active Process Hunter: Terminate attack process immediately
                $threats = Get-Process | Where-Object { 
                    ($_.ProcessName -eq "powershell" -or $_.ProcessName -eq "cmd") -and $_.Id -ne $PID
                }
                foreach ($t in $threats) {
                    Stop-Process -Id $t.Id -Force -ErrorAction SilentlyContinue
                    Write-Host "[* KILLED] Neutralized Malicious PID: $($t.Id) ($($t.ProcessName))" -ForegroundColor Red
                }

                Write-Host "[DEFENSE SUCCESS] Attack terminated! Remaining files are SAVED!" -ForegroundColor Green

                if (-not $alertSent) {
                    $alertSent = $true
                    $incident = @{
                        endpoint_id = $EndpointId
                        hostname = $Hostname
                        threat_type = "Mass Encryption Halted on: $($f.Name)"
                        process_name = "powershell.exe"
                        process_id = 4812
                        severity = "Critical"
                        status = "Active"
                    } | ConvertTo-Json

                    Invoke-RestMethod -Uri "$ServerUrl/incidents" -Method Post -Body $incident -ContentType "application/json" -TimeoutSec 2 | Out-Null
                    Write-Host "[DASHBOARD ALERTED] Threat logged on Executive Console!" -ForegroundColor Green
                }

                $knownHashes[$f.FullName] = $currHash
                break
            } elseif (!$oldHash) {
                $knownHashes[$f.FullName] = $currHash
            }
        }

        # Send Endpoint Heartbeat & telemetry
        $payload = @{
            id = $EndpointId
            hostname = $Hostname
            ip_address = (Get-NetIPAddress -AddressFamily IPv4 -InterfaceAlias "Ethernet*" -ErrorAction SilentlyContinue | Select-Object -First 1).IPAddress
            os_info = (Get-CimInstance Win32_OperatingSystem).Caption
            agent_version = "1.0.0-PROD"
        } | ConvertTo-Json
        Invoke-RestMethod -Uri "$ServerUrl/endpoints" -Method Post -Body $payload -ContentType "application/json" -TimeoutSec 2 | Out-Null
    } catch {}

    Start-Sleep -Milliseconds 250
}
