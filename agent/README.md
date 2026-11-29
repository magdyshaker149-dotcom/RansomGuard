# RansomGuard Local Defense Agent (C# / .NET)

The autonomous endpoint protection agent for Windows machines in the RansomGuard ecosystem.

---

## Capabilities

1. **Auto-Discovery & Dynamic Registration:**
   - Detects local Hostname, IP address, OS version, and registers with the Central FastAPI server (`POST /api/v1/endpoints`).
   - Periodic heartbeat keep-alive loop.

2. **Canary Honey-Token Tripwire (`C:\RansomGuard_Canary`):**
   - Automatically generates decoy documents (`executive_passwords.docx`, `q4_financial_statement_2026.xlsx`, `customer_database.sql`).
   - Uses real-time `FileSystemWatcher` to detect tampering or renaming.

3. **Shannon Entropy Engine:**
   - Measures entropy score ($0.0$ to $8.0$). Flags buffers with entropy $> 7.5$ as suspect encryption.

4. **Autonomous Local Incident Response (Mode A: Standalone):**
   - Locates and kills the malicious process modifying the canary files (`Process.Kill()`), protecting critical Windows system processes.

5. **Centralized Incident Ingestion (Mode B: Network):**
   - Transmits threat telemetry to the FastAPI backend, broadcasting live alerts to the Executive WPF Dashboard.

---

## How to Run on Windows Server / Endpoint

```powershell
# Navigate to agent directory
cd "C:\Users\Magdy Shaker\Downloads\scratch\ransomguard-agent"

# Run with target server IP
dotnet run http://192.168.101.135:8000
```

---

## How to Simulate an Attack

In a separate PowerShell window on the same machine:
```powershell
.\simulate_attack.ps1
```
Watch the Agent immediately detect the attack, calculate high entropy, kill the simulated process, and report the incident to the Executive Dashboard!
