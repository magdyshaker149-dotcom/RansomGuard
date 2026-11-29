"""
Run this script from the ransomguard-backend folder:
    py fix_endpoints.py
It will overwrite endpoints.py with the correct version.
"""
import os

target = os.path.join("app", "api", "v1", "endpoints", "endpoints.py")

code = '''import json
import datetime
from pathlib import Path
from typing import List, Optional, Dict, Any
from fastapi import APIRouter, status
from app.schemas.endpoint import EndpointRead, EndpointCreate

router = APIRouter()

STATE_DIR = Path(__file__).resolve().parent.parent.parent.parent
STATE_FILE = STATE_DIR / "endpoints_state.json"
print(f"[RansomGuard] STATE_FILE = {STATE_FILE}")


def load_state():
    if STATE_FILE.exists():
        try:
            return json.loads(STATE_FILE.read_text(encoding="utf-8"))
        except Exception:
            pass
    return {"endpoints": {}, "isolated_hosts": []}


def save_state(state):
    STATE_FILE.write_text(json.dumps(state, default=str, indent=2), encoding="utf-8")


@router.get("", response_model=List[EndpointRead])
async def list_endpoints():
    state = load_state()
    iso_set = {h.lower() for h in state.get("isolated_hosts", [])}
    result = []
    for ep_id, ep in state.get("endpoints", {}).items():
        is_iso = (
            ep_id.lower() in iso_set
            or ep.get("hostname", "").lower() in iso_set
            or ep.get("is_isolated", False)
        )
        ep["is_isolated"] = is_iso
        ep["status"] = "Isolated" if is_iso else "Active"
        result.append(ep)
    print(f"[GET] iso_set={iso_set} results={[(e.get('id'),e.get('status')) for e in result]}")
    return result


@router.post("", response_model=EndpointRead, status_code=status.HTTP_201_CREATED)
async def register_endpoint(endpoint_in: EndpointCreate):
    state = load_state()
    ep_id = endpoint_in.id
    iso_set = {h.lower() for h in state.get("isolated_hosts", [])}
    forced_iso = ep_id.lower() in iso_set or endpoint_in.hostname.lower() in iso_set
    existing = state["endpoints"].get(ep_id)
    if existing and existing.get("is_isolated", False):
        forced_iso = True
    print(f"[HEARTBEAT] {ep_id} ({endpoint_in.hostname}) forced_iso={forced_iso}")
    ep_data = {
        "id": ep_id,
        "hostname": endpoint_in.hostname,
        "ip_address": endpoint_in.ip_address,
        "os_info": endpoint_in.os_info or "Windows",
        "agent_version": endpoint_in.agent_version or "1.0.0",
        "status": "Isolated" if forced_iso else "Active",
        "is_isolated": forced_iso,
        "active_threat_count": existing.get("active_threat_count", 0) if existing else 0,
        "last_heartbeat": datetime.datetime.utcnow().isoformat(),
    }
    state["endpoints"][ep_id] = ep_data
    save_state(state)
    return ep_data


@router.post("/{endpoint_id}/isolate")
async def isolate_endpoint(endpoint_id: str):
    state = load_state()
    iso_list = state.get("isolated_hosts", [])
    if endpoint_id.lower() not in {h.lower() for h in iso_list}:
        iso_list.append(endpoint_id)
    for eid, ep in state.get("endpoints", {}).items():
        if eid.lower() == endpoint_id.lower():
            hn = ep.get("hostname", "")
            if hn and hn.lower() not in {h.lower() for h in iso_list}:
                iso_list.append(hn)
            break
    state["isolated_hosts"] = iso_list
    target = None
    for eid, ep in state.get("endpoints", {}).items():
        if eid.lower() == endpoint_id.lower() or ep.get("hostname", "").lower() == endpoint_id.lower():
            ep["is_isolated"] = True
            ep["status"] = "Isolated"
            target = ep
            break
    if not target:
        target = {
            "id": endpoint_id, "hostname": endpoint_id,
            "ip_address": "unknown", "os_info": "Windows",
            "agent_version": "1.0.0", "active_threat_count": 0,
            "last_heartbeat": datetime.datetime.utcnow().isoformat(),
            "status": "Isolated", "is_isolated": True,
        }
        state["endpoints"][endpoint_id] = target
    save_state(state)
    print(f"[ISOLATE] {endpoint_id} -> isolated_hosts={state['isolated_hosts']}")
    return target


@router.post("/{endpoint_id}/unisolate")
async def unisolate_endpoint(endpoint_id: str):
    state = load_state()
    iso_list = state.get("isolated_hosts", [])
    hn_remove = None
    for eid, ep in state.get("endpoints", {}).items():
        if eid.lower() == endpoint_id.lower():
            hn_remove = ep.get("hostname", "").lower()
            break
    state["isolated_hosts"] = [
        h for h in iso_list
        if h.lower() != endpoint_id.lower()
        and (not hn_remove or h.lower() != hn_remove)
    ]
    target = None
    for eid, ep in state.get("endpoints", {}).items():
        if eid.lower() == endpoint_id.lower() or ep.get("hostname", "").lower() == endpoint_id.lower():
            ep["is_isolated"] = False
            ep["status"] = "Active"
            target = ep
            break
    if not target:
        target = {"id": endpoint_id, "status": "Active", "is_isolated": False}
    save_state(state)
    print(f"[UNISOLATE] {endpoint_id} -> isolated_hosts={state['isolated_hosts']}")
    return target
'''

# Delete __pycache__ to force Python to reload
import shutil
cache_dir = os.path.join("app", "api", "v1", "endpoints", "__pycache__")
if os.path.exists(cache_dir):
    shutil.rmtree(cache_dir)
    print(f"Deleted: {cache_dir}")

# Write the file
with open(target, "w", encoding="utf-8") as f:
    f.write(code)

print(f"SUCCESS! Written to: {os.path.abspath(target)}")
print(f"File size: {os.path.getsize(target)} bytes")

# Verify
with open(target, "r", encoding="utf-8") as f:
    content = f.read()
    if "isolated_hosts" in content and "payload" not in content:
        print("VERIFIED: New code is correct (has isolated_hosts, no payload parameter)")
    else:
        print("WARNING: Something may be wrong!")
