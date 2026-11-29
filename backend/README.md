# RansomGuard — FastAPI Central Backend & PostgreSQL Models

Central threat intelligence, heuristic telemetry ingest, and incident orchestration API for the RansomGuard defense ecosystem.

---

## Architecture Overview

- **Framework**: FastAPI (Async)
- **Database**: PostgreSQL with async SQLAlchemy 2.0 (`asyncpg`)
- **Data Validation**: Pydantic v2
- **Key Capabilities**:
  - Live incident feed streaming (`GET /api/v1/incidents`)
  - Endpoint registration & heartbeat telemetry (`/api/v1/endpoints`)
  - Remote emergency host network isolation (`POST /api/v1/endpoints/{id}/isolate`)
  - Protected network reconnect with administrative override credential validation (`POST /api/v1/endpoints/{id}/unisolate`)
  - Incident response process mitigation (`POST /api/v1/incidents/{id}/mitigate`)

---

## Running the Backend

### Option 1: Docker Compose (Recommended)
```bash
docker compose up -d
```
This boots up PostgreSQL 16 on port 5432 and the FastAPI server on port 8000.

### Option 2: Local Python Virtual Environment
```powershell
python -m venv venv
.\venv\Scripts\Activate.ps1
pip install -r requirements.txt
uvicorn app.main:app --reload --port 8000
```

Interactive Swagger UI documentation is available at:  
👉 **http://localhost:8000/docs**
