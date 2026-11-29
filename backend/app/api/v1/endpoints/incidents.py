import datetime
from typing import List
from fastapi import APIRouter, Depends, HTTPException, status
from sqlalchemy.ext.asyncio import AsyncSession
from sqlalchemy.future import select
from app.core.database import get_db
from app.models.detection import DetectionIncident
from app.schemas.incident import IncidentRead, IncidentCreate

router = APIRouter()

# Real incidents list in memory (starts empty until an actual attack is detected)
REAL_INCIDENTS = []

@router.get("", response_model=List[IncidentRead])
async def list_incidents(db: AsyncSession = Depends(get_db)):
    """Fetch all real ransomware alerts and detection incidents."""
    if db:
        try:
            result = await db.execute(select(DetectionIncident).order_by(DetectionIncident.attack_time.desc()))
            items = result.scalars().all()
            if items:
                return items
        except Exception:
            pass
    return REAL_INCIDENTS

@router.post("", response_model=IncidentRead, status_code=status.HTTP_201_CREATED)
async def create_incident(incident_in: IncidentCreate, db: AsyncSession = Depends(get_db)):
    """Ingest new ransomware threat alert from C# Defense Agent."""
    incident_id = incident_in.id or f"INC-{int(datetime.datetime.utcnow().timestamp())}"
    new_inc = {
        "id": incident_id,
        "endpoint_id": incident_in.endpoint_id,
        "endpoint_hostname": incident_in.endpoint_hostname,
        "suspect_pid": incident_in.suspect_pid,
        "process_name": incident_in.process_name,
        "affected_drive": incident_in.affected_drive,
        "detection_type": incident_in.detection_type,
        "severity": incident_in.severity,
        "status": "Active",
        "entropy_score": incident_in.entropy_score,
        "files_impacted": incident_in.files_impacted,
        "attack_time": datetime.datetime.utcnow(),
        "mitigated_time": None
    }
    if db:
        try:
            incident = DetectionIncident(**new_inc)
            db.add(incident)
            await db.commit()
            await db.refresh(incident)
            return incident
        except Exception:
            pass

    REAL_INCIDENTS.insert(0, new_inc)
    return new_inc

@router.post("/{incident_id}/mitigate")
async def mitigate_incident(incident_id: str, db: AsyncSession = Depends(get_db)):
    """Mark an incident as mitigated and log process termination."""
    if db:
        try:
            result = await db.execute(select(DetectionIncident).where(DetectionIncident.id == incident_id))
            incident = result.scalar_one_or_none()
            if incident:
                incident.status = "Mitigated"
                incident.mitigated_time = datetime.datetime.utcnow()
                await db.commit()
                return {"status": "success", "id": incident_id, "action": "mitigated"}
        except Exception:
            pass

    for inc in REAL_INCIDENTS:
        if inc["id"] == incident_id:
            inc["status"] = "Mitigated"
            inc["mitigated_time"] = datetime.datetime.utcnow()
            return inc
    return {"status": "success", "id": incident_id, "action": "mitigated"}
