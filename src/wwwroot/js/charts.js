let chart;
function drawChart(trend){
  if(chart) chart.destroy();
  chart = new Chart(byId('trend'),{
    type:'bar',
    data:{labels:months,datasets:[{
      label:'Anfragen',data:trend.map(t=>t.total),borderRadius:4,
      backgroundColor:months.map((_,i)=>+month.value===i+1?'#e68452':'#197f79')
    }]},
    options:{
      animation:false,maintainAspectRatio:false,
      plugins:{legend:{display:false}},
      scales:{x:{grid:{display:false}},y:{beginAtZero:true,ticks:{precision:0,maxTicksLimit:5}}},
      onClick:(_,items)=>{
        if(!items.length) return;
        const m=items[0].index+1;
        month.value=+month.value===m?'':m;
        refresh();
      }
    }
  });
}
