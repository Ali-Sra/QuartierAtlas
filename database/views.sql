CREATE OR REPLACE VIEW quartieratlas.monthly AS
SELECT district, service, month, count(*) AS total,
       sum(served) AS served, count(*)-sum(served) AS open_count,
       round(100.0*avg(served),1) AS rate
FROM quartieratlas.requests GROUP BY district, service, month;
