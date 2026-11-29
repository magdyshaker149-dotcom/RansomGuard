import datetime
from contextlib import asynccontextmanager
from fastapi import FastAPI
from fastapi.middleware.cors import CORSMiddleware
from app.core.config import settings
from app.core.database import engine, Base, AsyncSessionLocal
from app.api.v1.api import api_router

async def seed_initial_data():
    if not AsyncSessionLocal:
        return
    try:
        from sqlalchemy.future import select
        from app.models import Endpoint, DetectionIncident
        async with AsyncSessionLocal() as session:
            res = await session.execute(select(Endpoint))
            existing_ep = res.scalars().first()
            if not existing_ep:
                sample_endpoints = [
                    Endpoint(id="EP-01", hostname="DESKTOP-HR-04", ip_address="192.168.10.45", os_info="Windows 11 Enterprise 64-bit", status="Compromised", is_isolated=False, active_threat_count=1),
                    Endpoint(id="EP-02", hostname="FINANCE-PC-01", ip_address="192.168.10.82", os_info="Windows 10 Pro 64-bit", status="Isolated", is_isolated=True, active_threat_count=0),
                    Endpoint(id="EP-03", hostname="SRV-FILE-SHARE", ip_address="192.168.1.10", os_info="Windows Server 2022 Standard", status="Active", is_isolated=False, active_threat_count=0),
                    Endpoint(id="EP-04", hostname="DEV-WS-12", ip_address="192.168.20.114", os_info="Windows 11 Pro 64-bit", status="Active", is_isolated=False, active_threat_count=0),
                    Endpoint(id="EP-05", hostname="EXEC-LAPTOP-01", ip_address="192.168.10.15", os_info="Windows 11 Enterprise 64-bit", status="Active", is_isolated=False, active_threat_count=0)
                ]
                session.add_all(sample_endpoints)
                await session.commit()
    except Exception as e:
        print(f"Notice: Initial data seeding skipped: {e}")

@asynccontextmanager
async def lifespan(app: FastAPI):
    # Startup: create tables if database engine is active
    if engine is not None:
        try:
            async with engine.begin() as conn:
                await conn.run_sync(Base.metadata.create_all)
            await seed_initial_data()
        except Exception as e:
            print(f"Database connection notice: {e}")
    else:
        print("INFO: RansomGuard API initialized in high-speed in-memory mode.")
    yield
    # Shutdown
    if engine is not None:
        await engine.dispose()

app = FastAPI(
    title=settings.PROJECT_NAME,
    openapi_url=f"{settings.API_V1_STR}/openapi.json",
    docs_url="/docs",
    redoc_url="/redoc",
    lifespan=lifespan
)

# CORS
app.add_middleware(
    CORSMiddleware,
    allow_origins=settings.CORS_ORIGINS,
    allow_credentials=True,
    allow_methods=["*"],
    allow_headers=["*"],
)

# Include API Router
app.include_router(api_router, prefix=settings.API_V1_STR)

@app.get("/", tags=["Health"])
async def root():
    return {
        "status": "online",
        "service": "RansomGuard Central Defense API",
        "version": "1.0.0",
        "swagger_docs": "/docs"
    }
