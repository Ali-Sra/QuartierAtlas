async function refresh(){
  const id = ++version;
  try {
    const result = await getAtlas(month.value,service.value,district);
    if(id===version) render(result);
  } catch {
    if(id===version) byId('scope').textContent='Aktualisierung fehlgeschlagen. Bitte neu laden.';
  }
}
refresh();
