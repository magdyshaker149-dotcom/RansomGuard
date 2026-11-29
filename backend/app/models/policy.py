import datetime
from sqlalchemy import Column, Integer, String, Boolean, Float, Text, DateTime
from app.core.database import Base

class ProtectionPolicy(Base):
    __tablename__ = "policies"

    id = Column(Integer, primary_key=True, index=True, autoincrement=True)
    name = Column(String(100), nullable=False)
    description = Column(String(255), nullable=True)
    is_active = Column(Boolean, default=True)
    auto_isolate_on_critical = Column(Boolean, default=True)
    entropy_threshold = Column(Float, default=7.5)
    max_files_modified_per_minute = Column(Integer, default=50)
    canary_paths = Column(Text, default='["C:\\\\ProgramData\\\\Canary\\\\tripwire.docx", "C:\\\\Users\\\\Public\\\\canary.xlsx"]')
    created_at = Column(DateTime, default=datetime.datetime.utcnow)
