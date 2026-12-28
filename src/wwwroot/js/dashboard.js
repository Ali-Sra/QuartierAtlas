const byId = id => document.getElementById(id);
const month = byId('month'), service = byId('service');
const months = 'Jan Feb Mär Apr Mai Jun Jul Aug Sep Okt Nov Dez'.split(' ');
months.forEach((m,i) => month.add(new Option(m, i+1)));
const colors = ['#f5aa7c','#f5d69c','#94dace','#389994','#125863'];
const labels = ['< 60 %','60 – < 70 %','70 – < 80 %','80 – < 90 %','≥ 90 %'];
document.querySelector('.legend').innerHTML = labels.map((l,i) =>
  `<span><i style="background:${colors[i]}"></i>${l}</span>`).join('');
const fmt = n => n.toLocaleString('de-DE');
const percent = n => n == null ? '–' : fmt(n)+' %';
let district = '', version = 0;

function render({summary,areas,trend}) {
  byId('scope').textContent = [district || 'Gesamtstadt',service.value || 'Alle Angebote',
    months[month.value-1] || 'Gesamtjahr'].join('  /  ');
  byId('cards').innerHTML = ['Anfragen','Versorgt','Offen','Versorgungsquote'].map((l,i)=>
    `<div>${l}<strong>${[fmt(summary.total),fmt(summary.served),fmt(summary.open),percent(summary.rate)][i]}</strong></div>`).join('');
  drawMap(areas);
  const ranked = [...areas].sort((a,b)=>b.stats.open-a.stats.open);
  const max = ranked[0].stats.open;
  byId('note').textContent = max ? `${ranked[0].name} liegt mit ${max} offenen Anfragen an erster Stelle.` : 'Keine offenen Anfragen.';
  byId('ranking').innerHTML = ranked.map(({name,stats})=>
    `<button class="bar ${name===district?'active':''}"><span>${name}</span><div><em style="width:${100*stats.open/(max||1)}%"></em></div><b>${stats.open}</b></button>`).join('');
  document.querySelectorAll('.bar').forEach((el,i)=>el.onclick=()=>selectArea(ranked[i].name));
  drawChart(trend);
}
