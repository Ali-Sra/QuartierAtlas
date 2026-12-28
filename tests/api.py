"""Integration checks against a running local instance. Standard library only."""
import csv
import json
from urllib.request import urlopen
from urllib.error import HTTPError

def read(path):
    with urlopen('http://127.0.0.1:5180/api/' + path, timeout=5) as response:
        return response.read().decode('utf-8-sig')

atlas = json.loads(read('atlas'))
assert atlas['summary'] == dict(total=3257, served=2547, open=710, rate=78.2)
assert len(atlas['areas']) == len(json.loads(read('areas.geojson'))['features']) == 9
for key in ('total', 'served', 'open'):
    assert sum(a['stats'][key] for a in atlas['areas']) == atlas['summary'][key]
    assert sum(m[key] for m in atlas['trend']) == atlas['summary'][key]

rows = list(csv.DictReader(read('requests.csv').splitlines(), delimiter=';'))
assert len(rows) == 3257
for month in range(1,13):
    selected = [r for r in rows if r['Monat'] == str(month)
                and r['Quartier'] == 'Seegarten' and r['Angebot'] == 'Wohnen']
    result = json.loads(read(f'atlas?service=Wohnen&district=Seegarten&month={month}'))
    assert result['summary']['total'] == len(selected)
    assert result['summary']['served'] == sum(int(r['Versorgt']) for r in selected)
    assert result['summary'] == result['trend'][month-1]

for query in ('month=13','month=0','service=unbekannt','district=xyz'):
    try:
        read('atlas?' + query)
        raise AssertionError(query)
    except HTTPError as error:
        assert error.code == 400
print('API, CSV, GeoJSON und Filter erfolgreich geprüft.')
