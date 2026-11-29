from datetime import datetime
from typing import Optional
from pydantic import BaseModel

class IncidentBase(BaseModel):
    endpoint_id: str
    endpoint_hostname: str
    suspect_pid: int
    process_name: str
    affected_drive: str
    detection_type: str = "Canary File Tampering"
    severity: str = "CRITICAL"
    entropy_score: float = 7.5
    files_impacted: int = 1

class IncidentCreate(IncidentBase):
    id: Optional[str] = None

class IncidentRead(IncidentBase):
    id: str
    status: str
    attack_time: datetime
    mitigated_time: Optional[datetime] = None

    class Config:
        from_attributes = True
