async function getAtlas(month, service, district) {
  const params = new URLSearchParams();
  if (month) params.set('month',month);
  if (service) params.set('service',service);
  if (district) params.set('district',district);
  const response = await fetch('/api/atlas?'+params);
  if (!response.ok) throw new Error('Datenabruf fehlgeschlagen');
  return response.json();
}
