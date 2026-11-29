from datetime import datetime
from typing import Optional
from pydantic import BaseModel

class EndpointBase(BaseModel):
    hostname: str
    ip_address: str
    os_info: Optional[str] = "Windows 11 Pro 64-bit"
    agent_version: Optional[str] = "1.0.0"

class EndpointCreate(EndpointBase):
    id: str

class EndpointRead(EndpointBase):
    id: str
    status: str
    is_isolated: bool
    active_threat_count: int = 0
    last_heartbeat: datetime

    class Config:
        from_attributes = True

class EndpointActionPayload(BaseModel):
    action: str
    auth_key: Optional[str] = None
    operator: Optional[str] = "SecOps Lead"
