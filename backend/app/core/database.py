from typing import AsyncGenerator
from sqlalchemy.orm import declarative_base
from app.core.config import settings

Base = declarative_base()

try:
    import greenlet
    from sqlalchemy.ext.asyncio import create_async_engine, AsyncSession, async_sessionmaker

    engine = create_async_engine(
        settings.DATABASE_URL,
        echo=False,
        future=True,
        pool_pre_ping=True
    )

    AsyncSessionLocal = async_sessionmaker(
        bind=engine,
        class_=AsyncSession,
        expire_on_commit=False,
        autocommit=False,
        autoflush=False
    )
except (ImportError, Exception) as e:
    # If greenlet or async driver is not installed, fallback gracefully to in-memory mode
    engine = None
    AsyncSessionLocal = None
    print(f"Notice: Running in lightweight in-memory mode ({e})")

async def get_db() -> AsyncGenerator:
    if AsyncSessionLocal:
        async with AsyncSessionLocal() as session:
            try:
                yield session
            finally:
                await session.close()
    else:
        yield None
