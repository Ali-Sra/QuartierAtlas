-- Parameters are supplied by DatabaseSeeder. Import only into an empty model.
INSERT INTO quartieratlas.requests(id, month, service, lon, lat, served, district)
SELECT id, month, service, lon, lat, served, district
FROM jsonb_to_recordset(CAST(@payload AS jsonb)) AS r(
    id int, month int, service text, lon float8, lat float8, served int, district text
);
