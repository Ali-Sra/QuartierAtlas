service.onchange=month.onchange=()=>refresh();
byId('reset').onclick=()=>{district=service.value=month.value='';refresh()};

function selectArea(name){
  district = district===name ? '' : name;
  refresh();
}
