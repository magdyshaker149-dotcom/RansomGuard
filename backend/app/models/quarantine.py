import datetime
from sqlalchemy import Column, Integer, String, DateTime, ForeignKey, Text
from sqlalchemy.orm import relationship
from app.core.database import Base

class QuarantineAction(Base):
    __tablename__ = "quarantine_actions"

    id = Column(Integer, primary_key=True, index=True, autoincrement=True)
    endpoint_id = Column(String(50), ForeignKey("endpoints.id", ondelete="CASCADE"), nullable=False)
    incident_id = Column(String(50), nullable=True)
    action_type = Column(String(50), nullable=False) # ISOLATE_NETWORK, UNISOLATE_NETWORK, PROCESS_KILL
    status = Column(String(50), default="SUCCESS") # SUCCESS, FAILED
    operator = Column(String(100), default="SecOps Lead")
    details = Column(Text, nullable=True)
    executed_at = Column(DateTime, default=datetime.datetime.utcnow)

    endpoint = relationship("Endpoint", back_populates="quarantines")


class AuditLog(Base):
    __tablename__ = "audit_logs"

    id = Column(Integer, primary_key=True, index=True, autoincrement=True)
    action = Column(String(100), nullable=False)
    target_resource = Column(String(255), nullable=True)
    details = Column(Text, nullable=True)
    operator = Column(String(100), default="SecOps Lead")
    ip_address = Column(String(50), nullable=True)
    timestamp = Column(DateTime, default=datetime.datetime.utcnow)
