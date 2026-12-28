CREATE EXTENSION IF NOT EXISTS postgis;
CREATE SCHEMA IF NOT EXISTS quartieratlas;
CREATE TABLE IF NOT EXISTS quartieratlas.districts (
    name text PRIMARY KEY, boundary geometry(Polygon,4326) NOT NULL CHECK (ST_IsValid(boundary))
);
CREATE TABLE IF NOT EXISTS quartieratlas.requests (
    id int PRIMARY KEY, month int NOT NULL CHECK (month BETWEEN 1 AND 12),
    service text NOT NULL, lon double precision NOT NULL, lat double precision NOT NULL,
    served int NOT NULL CHECK (served IN (0,1)),
    district text NOT NULL REFERENCES quartieratlas.districts(name),
    position geometry(Point,4326) GENERATED ALWAYS AS (ST_SetSRID(ST_MakePoint(lon,lat),4326)) STORED
);
CREATE INDEX IF NOT EXISTS ix_boundary ON quartieratlas.districts USING gist(boundary);
CREATE INDEX IF NOT EXISTS ix_position ON quartieratlas.requests USING gist(position);
