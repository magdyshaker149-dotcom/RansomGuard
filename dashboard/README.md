# RansomGuard Executive Desktop Dashboard (WPF / .NET 8.0)

A modern, high-performance Desktop Executive Threat Console built with **WPF** and **C# (.NET 8.0 / 6.0+)** for the RansomGuard security system.

---

## Features

1. **Executive Dark-Mode UI Theme:**
   - Deep obsidian/slate palette (`#0B0F17`, `#111827`, `#1E293B`) with crimson attack indicators and cyan highlights.
   - 4 Live Metric Cards: Monitored Endpoints, Active Ransomware Threats, Isolated Systems, and Defense Engine Health.
2. **Devices Monitoring DataGrid:**
   - Real-time connected endpoint states: Hostname, IP Address, OS, Heartbeat, and Status (`Active`, `Isolated`, `Compromised`).
3. **Live Ransomware Incidents Feed:**
   - Real-time alert stream pulling from FastAPI (`GET /api/v1/incidents`): Suspect PID, Process Name, Affected Drive, Heuristic Entropy Score, Attack Time, and Severity.
4. **Administrative Action Infrastructure:**
   - **Emergency Isolate Endpoint:** Dispatches immediate network isolation payload (`POST /api/v1/endpoints/{id}/isolate`).
   - **Protected Secure Unisolate (Override):** An in-window security modal prompt requiring Security Officer authorization code (`RG-ADMIN-RELEASE-99` or custom secret) to re-enable network interfaces, logging the action for audits.
5. **Robust FastAPI Integration & Offline Simulation:**
   - Utilizes `System.Net.Http.HttpClient` with non-blocking `async/await`.
   - Automatic 5-second polling (`DispatcherTimer`) with manual refresh controls.
   - Graceful offline fallback with sample telemetry if the central server is not running during local evaluation.

---

## Project Structure

```
ransomguard-dashboard/
├── RansomGuard.Dashboard.csproj
├── App.xaml                      # Dark theme styles, button templates, DataGrid styling
├── App.xaml.cs
├── Models/
│   ├── EndpointDevice.cs         # Hostname, IP, Status, Heartbeat
│   └── RansomwareIncident.cs     # Suspect PID, Process, Drive, Entropy, Severity
├── Services/
│   └── RansomGuardApiClient.cs   # Async HTTP client interfacing with FastAPI endpoints
└── Views/
    ├── MainWindow.xaml           # Production XAML presentation
    └── MainWindow.xaml.cs        # Structural code-behind & async event handlers
```

---

## How to Build and Run

### Prerequisites
- .NET 6.0, 7.0, or 8.0+ SDK for Windows.
- Visual Studio 2022 (with .NET Desktop Development workload) or VS Code / Rider.

### Command Line
```powershell
# Navigate to the dashboard directory
cd C:\Users\LORD-laptop\.gemini\antigravity\scratch\ransomguard-dashboard

# Restore packages and run
dotnet build
dotnet run
```

---

## FastAPI Backend Contract Expected

- **`GET /api/v1/endpoints`**: Returns JSON array of connected endpoint agents.
- **`GET /api/v1/incidents`**: Returns JSON array of ransomware alerts and telemetry detections.
- **`POST /api/v1/endpoints/{id}/isolate`**: Isolates network adapters on the agent.
- **`POST /api/v1/endpoints/{id}/unisolate`**: Verifies authorization key and restores network adapters.
- **`POST /api/v1/incidents/{id}/mitigate`**: Terminates the suspect malicious process.
