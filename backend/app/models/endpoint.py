import datetime
from sqlalchemy import Column, String, Boolean, DateTime, Integer
from sqlalchemy.orm import relationship
from app.core.database import Base

class Endpoint(Base):
    __tablename__ = "endpoints"

    id = Column(String(50), primary_key=True, index=True) # e.g. "EP-01" or UUID
    hostname = Column(String(255), index=True, nullable=False)
    ip_address = Column(String(50), nullable=False)
    mac_address = Column(String(50), nullable=True)
    os_info = Column(String(255), default="Windows 11 Pro 64-bit")
    agent_version = Column(String(50), default="1.0.0")
    status = Column(String(50), default="Active") # Active, Isolated, Compromised, Offline
    is_isolated = Column(Boolean, default=False)
    api_key_hash = Column(String(255), nullable=True)
    active_threat_count = Column(Integer, default=0)
    last_heartbeat = Column(DateTime, default=datetime.datetime.utcnow)
    created_at = Column(DateTime, default=datetime.datetime.utcnow)

    # Relationships
    detections = relationship("DetectionIncident", back_populates="endpoint", cascade="all, delete-orphan")
    quarantines = relationship("QuarantineAction", back_populates="endpoint", cascade="all, delete-orphan")
