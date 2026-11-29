import datetime
from sqlalchemy import Column, String, Integer, Float, DateTime, ForeignKey, Text
from sqlalchemy.orm import relationship
from app.core.database import Base

class DetectionIncident(Base):
    __tablename__ = "detections"

    id = Column(String(50), primary_key=True, index=True) # e.g. "INC-8941"
    endpoint_id = Column(String(50), ForeignKey("endpoints.id", ondelete="CASCADE"), nullable=False)
    endpoint_hostname = Column(String(255), nullable=False)
    suspect_pid = Column(Integer, nullable=False)
    process_name = Column(String(255), nullable=False)
    affected_drive = Column(String(255), nullable=False)
    detection_type = Column(String(255), default="Canary File Tampering")
    severity = Column(String(50), default="CRITICAL") # CRITICAL, HIGH, MEDIUM, LOW
    status = Column(String(50), default="Active") # Active, Mitigated, Quarantined
    entropy_score = Column(Float, default=7.50)
    files_impacted = Column(Integer, default=0)
    attack_time = Column(DateTime, default=datetime.datetime.utcnow)
    mitigated_time = Column(DateTime, nullable=True)
    metadata_json = Column(Text, nullable=True)

    # Relationship
    endpoint = relationship("Endpoint", back_populates="detections")
