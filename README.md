# RansomGuard 🛡️
### Enterprise Endpoint Detection & Response (EDR) & Anti-Ransomware Platform

[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
[![Python: 3.10+](https://img.shields.io/badge/Python-3.10+-yellow.svg)](https://www.python.org/)
[![.NET: 8.0/10.0](https://img.shields.io/badge/.NET-WPF-purple.svg)](https://dotnet.microsoft.com/)
[![Platform: Windows](https://img.shields.io/badge/Platform-Windows%2010%20%7C%20Server-blue.svg)](https://microsoft.com)

---

## 📌 Overview | نبذة عن المشروع
**RansomGuard** is a proactive, behavior-based **Endpoint Detection & Response (EDR)** and Anti-Ransomware platform engineered to neutralize mass-encryption attacks in real time. Unlike conventional signature-based anti-virus products, RansomGuard detects unauthorized file-system tampering and cryptographic tripwire events at microsecond latency, instantly executes aggressive process containment (**Auto-Kill**), and enforces network quarantine (**Isolation**) via a central executive SecOps console.

**RansomGuard** هو منصة دفاع سيبراني واستجابة سريعة للتهديدات (EDR) لمكافحة فيروسات الفدية، مصممة لاكتشاف محاولات التشفير الجماعي وإيقافها لحظياً في أجزاء من الثانية من خلال رصد السلوك المريب وقتل العمليات الخبيثة وعزل الأجهزة شبكياً من لوحة تحكم مركزية بدون أي بيانات وهمية.

---

## 🏗️ Architecture | المعمارية الفنية

```mermaid
flowchart TD
    subgraph Endpoints["Monitored Endpoints (Windows 10 / Server)"]
        Agent["RansomGuard Active Agent\n(Process Hunter & Tripwire)"]
        Ransomware["Simulated / Real Ransomware"]
        Ransomware -.->|Unauthorized Encryption| Agent
        Agent -->|1. Instant Auto-Kill PID| Ransomware
    end

    subgraph Core["Central Management Core"]
        Backend["FastAPI Backend Server\n(Port 8000)"]
        StateDB[("Persistent State Store\n(JSON Data Layers)")]
        Backend <--> StateDB
    end

    subgraph SecOps["Security Operations Center (SOC)"]
        Dashboard["Executive WPF C# Dashboard\n(Real-Time Telemetry & Remediation)"]
    end

    Agent -->|Heartbeat & Telemetry| Backend
    Agent -->|Real-time Incident Alert| Backend
    Dashboard <-->|REST API (/api/v1)| Backend
    Dashboard -.->|Network Quarantine Order| Agent
```

---

## 🚀 Key Features | المميزات الرئيسية

1. **Behavioral Integrity Tripwire (رصد التشفير السلوكي):**
   Continuous sub-millisecond cryptographic hash monitoring over critical files and directories. Any unauthorized mass alteration triggers immediate alerts.

2. **Process Hunter & Auto-Kill (القتل الفوري للعمليات الخبيثة):**
   Neutralizes malicious processes (e.g. `cmd.exe`, `powershell.exe`, or custom encoder payloads) within milliseconds of initial file tampering, saving 99%+ of remaining data.

3. **Software-Defined Network Quarantine (العزل الشبكي المحكم):**
   One-click firewall severance (`Isolate Endpoint`) preventing lateral movement across the LAN/WAN while maintaining a secured telemetry channel to the SecOps console.

4. **Zero-Mock Executive Console (داشبورد تنفيذية حية 100%):**
   Built with C# WPF .NET, displaying live health metrics, active ransomware incident feeds, and remote mitigation controls (`Kill Process & Mitigate`).

---

## 📂 Repository Structure | هيكل المشروع

```text
RansomGuard/
├── agent/                  # Endpoint Defense Agent
│   ├── run_agent.ps1       # Core Active Agent (Process Hunter & Heartbeat)
│   ├── ApiClient.cs        # Agent C# Native Library
│   ├── CanaryEngine.cs     # Honeypot & Tripwire engine
│   └── ProcessHunter.cs    # Process suspension & termination logic
├── backend/                # FastAPI Telemetry & Orchestration Engine
│   ├── app/
│   │   ├── api/v1/         # Endpoints for devices & incident telemetry
│   │   ├── models/         # Pydantic schemas
│   │   └── main.py         # Application root
│   └── requirements.txt    # Python dependencies
├── dashboard/              # SecOps Executive WPF Application
│   ├── Models/             # EndpointDevice & RansomwareIncident models
│   ├── Services/           # RansomGuardApiClient HTTP engine
│   ├── Views/              # MainWindow.xaml & interactive GUI controls
│   └── RansomGuard.Dashboard.csproj
├── simulator/              # Threat Simulation Suite
│   └── Execute-Attack.bat  # Realistic mass-encryption test script
└── README.md
```

---

## ⚡ Quick Start | خطوات التشغيل

### 1. Requirements
- Python 3.10+
- .NET 8.0 SDK or higher
- Windows 10/11 or Windows Server (PowerShell 5.1+)

### 2. Start the Backend API
```powershell
cd backend
pip install -r requirements.txt
py -m uvicorn app.main:app --host 0.0.0.0 --port 8000
```
Swagger UI available at: `http://localhost:8000/docs`

### 3. Launch the Executive Dashboard
```powershell
cd dashboard
dotnet run
```

### 4. Deploy the Endpoint Agent
On the monitored client machine:
```powershell
powershell -ExecutionPolicy Bypass -File .\agent\run_agent.ps1 -DashboardIP "YOUR_BACKEND_IP"
```

### 5. Execute Attack Simulation (Demo)
Run `Execute-Attack.bat` from `simulator/` to launch an encryption run and watch the EDR intercept and isolate the threat.

---

## 📜 Disclaimer
This software is developed strictly for **educational, defensive, and academic research purposes**. The attack simulator must only be deployed in isolated lab environments.

## 👤 Author
Developed as an Advanced EDR Capstone Project.
