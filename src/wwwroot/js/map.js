const atlasMap = L.map('map',{crs:L.CRS.Simple,zoomAnimation:false,fadeAnimation:false,markerZoomAnimation:false,zoomSnap:0.1,scrollWheelZoom:false,maxZoom:3});
const polygons = L.layerGroup().addTo(atlasMap);
let extent;
function fitCity(){
  atlasMap.invalidateSize({animate:false});
  atlasMap.fitBounds(extent,{padding:[10,14],animate:false});
  atlasMap.setMinZoom(atlasMap.getZoom()-0.4);
}
function drawMap(areas){
  polygons.clearLayers();
  const bounds = L.latLngBounds([]);
  for(const {name,ring,stats} of areas){
    const points = ring.slice(0,-1).map(([x,y])=>[(y-53.6)*10000,(x-10)*6000]);
    const level = [60,70,80,90].filter(t=>stats.rate>=t).length;
    const selected = name===district;
    const shape = L.polygon(points,{color:selected?'#112d42':'white', weight:selected?4:2,
      fillColor:stats.rate==null?'#ddd':colors[level],fillOpacity:1}).addTo(polygons);
    bounds.extend(shape.getBounds());
    shape.on('click',()=>selectArea(name));
    shape.on('mouseover',()=>shape.setStyle({fillOpacity:.78}));
    shape.on('mouseout',()=>shape.setStyle({fillOpacity:1}));
    const center = [0,1].map(k=>points.reduce((s,p)=>s+p[k],0)/points.length);
    const html = `<span style="color:${level>=4?'white':'#102f3c'}">${name}<b>${percent(stats.rate)}</b></span>`;
    L.marker(center,{keyboard:false,interactive:false,icon:L.divIcon({
      className:'map-label',html,iconSize:[112,40],iconAnchor:[56,18]
    })}).addTo(polygons);
  }
  if(!extent){
    extent=bounds;
    fitCity();
    window.addEventListener('resize',()=>{atlasMap.setMinZoom(-5);fitCity()});
  }
}
