document.querySelectorAll('a[href^="/api/"]').forEach(link=>{
  link.title = 'Vollständige Modelldaten herunterladen';
  link.setAttribute('download','');
});
