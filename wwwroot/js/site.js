function initMiniMap(id, points){const el=document.getElementById(id);if(!el||!window.L)return;const map=L.map(id,{scrollWheelZoom:false}).setView([-8.1116,-79.0287],12);L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png',{attribution:'&copy; OpenStreetMap'}).addTo(map);(points||[]).forEach(p=>{if(p.lat&&p.lng)L.circleMarker([p.lat,p.lng],{radius:8,color:'#062b36',weight:2,fillColor:p.score>=75?'#ed666b':p.score>=45?'#e9a33d':'#63dfcb',fillOpacity:.95}).addTo(map).bindPopup(`${p.district}<br>Prioridad: ${p.label}`)});}
function initFullMap(id,points){const el=document.getElementById(id);if(!el||!window.L)return;const map=L.map(id).setView([-8.1116,-79.0287],12);L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png',{attribution:'&copy; OpenStreetMap'}).addTo(map);(points||[]).forEach(p=>{if(p.lat&&p.lng)L.circleMarker([p.lat,p.lng],{radius:9,color:'#052c37',weight:2,fillColor:p.score>=75?'#ed666b':p.score>=45?'#e9a33d':'#63dfcb',fillOpacity:.95}).addTo(map).bindPopup(`<b>${p.district}</b><br>${p.type}<br>${p.count} reportes<br>Prioridad: ${p.score}/100 (${p.label})`)});}
function initLocationPicker(id,latId,lngId,addressId,statusId,cityId){
    const el=document.getElementById(id);
    if(!el||!window.L)return;
    const lat=document.getElementById(latId),lng=document.getElementById(lngId);
    const address=document.getElementById(addressId),status=document.getElementById(statusId);
    const citySelect=cityId?document.getElementById(cityId):null;
    const selectedCity=citySelect?.selectedOptions?.[0];
    const initialLat=Number(selectedCity?.dataset?.lat)||Number(lat?.value)||-8.1116;
    const initialLng=Number(selectedCity?.dataset?.lng)||Number(lng?.value)||-79.0287;
    const map=L.map(id).setView([initialLat,initialLng],14);
    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png',{attribution:'&copy; OpenStreetMap'}).addTo(map);
    let marker=null,lookupTimer=null,lastLookup=0,lookupSequence=0;
    async function findApproximateAddress(a,b){
        if(!address)return;
        const sequence=++lookupSequence;
        address.value='';
        if(status)status.textContent='Buscando una dirección aproximada…';
        // Nominatim solicita un intervalo mínimo entre consultas. Limitamos las búsquedas del selector.
        const wait=Math.max(0,1100-(Date.now()-lastLookup));
        await new Promise(resolve=>setTimeout(resolve,wait));
        if(sequence!==lookupSequence)return;
        lastLookup=Date.now();
        try{
            const url=`https://nominatim.openstreetmap.org/reverse?format=jsonv2&lat=${encodeURIComponent(a)}&lon=${encodeURIComponent(b)}&zoom=18&addressdetails=1`;
            const response=await fetch(url,{headers:{'Accept-Language':'es'}});
            if(!response.ok)throw new Error('No se pudo consultar el servicio de direcciones.');
            const data=await response.json();
            if(sequence!==lookupSequence)return;
            const x=data.address||{};
            const road=x.road||x.pedestrian||x.residential||x.path||x.neighbourhood||x.suburb;
            const number=x.house_number?` ${x.house_number}`:'';
            const area=x.suburb||x.neighbourhood||x.quarter||x.city_district;
            const district=x.city||x.town||x.municipality||x.county;
            const parts=[road?`${road}${number}`:null,area,district,x.state].filter((v,i,a)=>v&&a.indexOf(v)===i);
            address.value=parts.join(', ')||data.display_name||'';
            if(status)status.textContent=address.value?'Dirección aproximada encontrada. Puedes verificarla antes de enviar.':'No se encontró una dirección para este punto. Se guardarán las coordenadas.';
        }catch(error){
            if(sequence!==lookupSequence)return;
            if(status)status.textContent='No se pudo obtener la dirección. Se guardarán las coordenadas del mapa.';
        }
    }
    function setPoint(a,b,lookup=true){
        lat.value=Number(a).toFixed(6);lng.value=Number(b).toFixed(6);
        if(marker)marker.setLatLng([a,b]);
        else marker=L.marker([a,b],{draggable:true}).addTo(map);
        if(!marker._aquaDragBound){
            marker.on('dragend',e=>{const point=e.target.getLatLng();setPoint(point.lat,point.lng,true);});
            marker._aquaDragBound=true;
        }
        if(lookup){clearTimeout(lookupTimer);lookupTimer=setTimeout(()=>findApproximateAddress(a,b),350);}
    }
    map.on('click',e=>setPoint(e.latlng.lat,e.latlng.lng,true));
    window.setAquaPoint=setPoint;window.aquaPickerMap=map;
    setPoint(initialLat,initialLng,false);
    citySelect?.addEventListener('change',()=>{
        const option=citySelect.selectedOptions[0];
        const cityLat=Number(option?.dataset?.lat),cityLng=Number(option?.dataset?.lng);
        if(!Number.isFinite(cityLat)||!Number.isFinite(cityLng))return;
        map.setView([cityLat,cityLng],14);
        setPoint(cityLat,cityLng,false);
        if(address)address.value='';
        if(status)status.textContent='Mapa centrado en '+option.textContent.trim()+'. Puedes ajustar el punto exacto.';
    });
}
function useDeviceLocation(){if(!navigator.geolocation){alert('Tu navegador no permite geolocalización. Selecciona el punto manualmente.');return;}navigator.geolocation.getCurrentPosition(pos=>{const {latitude,longitude}=pos.coords;window.setAquaPoint(latitude,longitude);window.aquaPickerMap?.setView([latitude,longitude],15);},()=>alert('No fue posible obtener tu ubicación. Revisa los permisos o selecciona el punto manualmente.'),{enableHighAccuracy:true,timeout:10000});}


// Herramientas de accesibilidad
(function initAccessibility(){
    const root = document.documentElement;
    const toggle = document.getElementById('accessibilityToggle');
    const panel = document.getElementById('accessibilityPanel');
    if (!toggle || !panel) return;

    let fontLevel = 0;
    const maxFontLevel = 3;
    const applyFontSize = () => {
        // El atributo activa reglas CSS con zoom para escalar también
        // textos que originalmente tenían tamaños definidos en píxeles.
        if (fontLevel === 0) {
            root.removeAttribute('data-aqua-font-level');
        } else {
            root.setAttribute('data-aqua-font-level', String(fontLevel));
        }
        const decrease = document.getElementById('fontDecrease');
        const increase = document.getElementById('fontIncrease');
        if (decrease) decrease.disabled = fontLevel === 0;
        if (increase) increase.disabled = fontLevel === maxFontLevel;
    };

    toggle.addEventListener('click', () => {
        const isOpen = toggle.getAttribute('aria-expanded') === 'true';
        toggle.setAttribute('aria-expanded', String(!isOpen));
        panel.hidden = isOpen;
        if (!isOpen) panel.querySelector('button:not(:disabled)')?.focus();
    });

    document.getElementById('fontIncrease')?.addEventListener('click', () => {
        fontLevel = Math.min(fontLevel + 1, maxFontLevel);
        applyFontSize();
    });

    document.getElementById('fontDecrease')?.addEventListener('click', () => {
        fontLevel = Math.max(fontLevel - 1, 0);
        applyFontSize();
    });

    const contrast = document.getElementById('contrastToggle');
    contrast?.addEventListener('click', () => {
        const enabled = root.classList.toggle('aqua-high-contrast');
        contrast.setAttribute('aria-pressed', String(enabled));
    });

    document.getElementById('accessibilityReset')?.addEventListener('click', () => {
        fontLevel = 0;
        applyFontSize();
        root.classList.remove('aqua-high-contrast');
        contrast?.setAttribute('aria-pressed', 'false');
    });

    document.addEventListener('keydown', event => {
        if (event.key === 'Escape' && !panel.hidden) {
            panel.hidden = true;
            toggle.setAttribute('aria-expanded', 'false');
            toggle.focus();
        }
    });

    applyFontSize();
})();
