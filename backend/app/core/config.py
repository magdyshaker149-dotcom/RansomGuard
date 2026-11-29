from typing import List
from pydantic_settings import BaseSettings

class Settings(BaseSettings):
    PROJECT_NAME: str = "RansomGuard Central Defense API"
    API_V1_STR: str = "/api/v1"
    
    # Database Settings (PostgreSQL Async via asyncpg)
    POSTGRES_SERVER: str = "localhost"
    POSTGRES_USER: str = "postgres"
    POSTGRES_PASSWORD: str = "postgres"
    POSTGRES_DB: str = "ransomguard_db"
    POSTGRES_PORT: int = 5432
    DATABASE_URL: str = (
        f"postgresql+asyncpg://{POSTGRES_USER}:{POSTGRES_PASSWORD}@{POSTGRES_SERVER}:{POSTGRES_PORT}/{POSTGRES_DB}"
    )

    # JWT Security Settings
    SECRET_KEY: str = "ransomguard_super_secret_master_key_graduation_2026"
    ALGORITHM: str = "HS256"
    ACCESS_TOKEN_EXPIRE_MINUTES: int = 60 * 24  # 1 day

    # Administrative Override Recovery Key (for un-isolating quarantined hosts)
    ADMIN_OVERRIDE_KEY: str = "RG-ADMIN-RELEASE-99"

    # CORS
    CORS_ORIGINS: List[str] = ["*"]

    class Config:
        case_sensitive = True
        env_file = ".env"
        extra = "allow"

settings = Settings()
