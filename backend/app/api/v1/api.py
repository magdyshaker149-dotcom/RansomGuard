from fastapi import APIRouter
from app.api.v1.endpoints import incidents, endpoints

api_router = APIRouter()
api_router.include_router(incidents.router, prefix="/incidents", tags=["Incidents & Threat Feed"])
api_router.include_router(endpoints.router, prefix="/endpoints", tags=["Monitored Endpoints & Containment"])
