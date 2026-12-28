SELECT district, sum(open_count) AS open_requests
FROM quartieratlas.monthly GROUP BY district ORDER BY open_requests DESC;
SELECT r.id, d.name FROM quartieratlas.requests r
JOIN quartieratlas.districts d ON ST_Contains(d.boundary,r.position)
WHERE r.district <> d.name;
