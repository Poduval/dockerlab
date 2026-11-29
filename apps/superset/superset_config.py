import os

SECRET_KEY = os.environ["SUPERSET_SECRET_KEY"]
# metadata DB: Postgres when DATABASE_URL is set, otherwise throwaway sqlite
SQLALCHEMY_DATABASE_URI = os.environ.get("DATABASE_URL", "sqlite:////app/superset_home/superset.db")
