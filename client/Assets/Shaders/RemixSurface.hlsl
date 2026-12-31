#ifndef AC_REMIX_SURFACE_INCLUDED
#define AC_REMIX_SURFACE_INCLUDED

// Stable lattice in metres. Detail is band limited with the projected pixel
// footprint so looking along a road does not turn the grain into glitter.
float GroundHash(float2 p)
{
    float3 q=frac(p.xyx*float3(.1031,.1119,.1371));
    q+=dot(q,q.yzx+33.33);
    return frac((q.x+q.y)*q.z);
}
float Soil(float2 p)
{
    float2 c=floor(p),f=frac(p);
    f=f*f*(3-2*f);
    return lerp(lerp(GroundHash(c),GroundHash(c+float2(1,0)),f.x),
                lerp(GroundHash(c+float2(0,1)),GroundHash(c+1),f.x),f.y);
}
float BandWidth(float2 uv)
{
    return max(length(ddx(uv)),length(ddy(uv)));
}
half GroundStrip(float x,float halfWidth,float blur)
{
    return 1-smoothstep(halfWidth-blur,halfWidth+blur,abs(x));
}

// Street finishes use world metres. Filter the mortar and grain separately
// so a grazing angle never resolves a whole distant row as a bright line.
half3 CourtLight(half kind,float3 p,half3 n,half3 lit)
{
    float2 face=abs(n.y)>.68?p.xz:float2(abs(n.x)>.68?p.z:p.x,p.y);
    float px=max(.0001,BandWidth(face));
    half grain=1-smoothstep(.008,.051,px);
    half medium=1-smoothstep(.052,.35,px);
    half broad=Soil(face*.46+3.2)-.5;
    half mottle=Soil(face*2.3-.61)-.5;
    half fleck=Soil(face*34.7)-.5;
    half relief=1+.117*broad+.078*mottle*medium+.108*grain*fleck;
    if(kind==29) { // Lime wash darkens at the base and wears through in patches.
        half foot=1-smoothstep(.04,1.45,p.y+.31*mottle+.33*broad);
        half worn=smoothstep(.21,.43,broad*.44+mottle*.71+.12*fleck*grain);
        return lit*(relief-.163*foot-.103*worn*medium)+half3(.029,.013,.003)*worn*medium;
    }
    if(kind==33) { // Hard-packed sand with windblown aggregate.
        float drift=Soil(face*float2(.26,.082)+.53*broad);
        half dust=Soil(face*float2(8.1,6.4))-.5;
        return lit*(relief+.113*(drift-.55)+.085*dust*medium)+
            half3(.049,.042,.022)*grain*smoothstep(.31,.475,fleck);
    }
    bool roof=kind==32, street=kind==31;
    if(roof && abs(n.x)>abs(n.z)) face=face.yx;
    float2 unit=roof?float2(.28,.421):street?float2(.48,.286):float2(.89,.419);
    float2 tile=face/unit;
    float2 aa=clamp(fwidth(tile)*.63,.003,.32);
    half visible=1-smoothstep(.17,.72,px/min(unit.x,unit.y));
    if(!roof) {
        tile+=.043*float2(mottle,broad);
        tile.x+=.5*frac(floor(tile.y)*.5)*2+.08*GroundHash(floor(tile.yy));
    }
    float2 local=frac(tile)-.5;
    half variation=GroundHash(floor(tile))-.5;
    float2 inset=.5-abs(local);
    half seam=max(GroundStrip(inset.x,.009/unit.x,aa.x),GroundStrip(inset.y,.009/unit.y,aa.y));
    half shade=variation*(street?.145:.114)-.275*seam;
    if(roof) shade+=.124*cos(local.x*6.283185)+.084*local.y;
    else {
        float2 edge=abs(local)-float2(.426,.383);
        float chamfer=length(max(0,edge)*unit);
        shade-=.141*smoothstep(.016,.037,chamfer);
        shade+=.058*smoothstep(.3,.47,local.y);
    }
    return lit*(relief+shade*visible);
}

// Values match Art.Ground. Only tagged scenery enters these branches.
// Avoid screen-space noise so two players see the same material landmarks.
half3 SurfaceLight(half kind,float3 p,half3 n,half3 eye,half3 albedo,half3 lit)
{
    float2 uv=p.xz;
    float t=_Time.y;
    float pixel=BandWidth(uv);
    half detail=1-smoothstep(.017,.088,pixel);
    half middle=1-smoothstep(.09,.46,pixel);
    half rim=saturate(1-dot(n,eye));
    float3 r=reflect(-eye,n);
    UNITY_BRANCH
    if(kind<=13) { // Mown grass, worn earth
        float broad=Soil(uv*.34)+.43*Soil(uv*.96)-.715;
        half tuft=Soil(uv*float2(4.8,7.2))-.5;
        half grit=Soil(uv*float2(25,34))-.5;
        float shade=Soil(uv*.057+float2(.009*t,0));
        if(kind==12) {
            lit*=.94+broad*.18+tuft*middle*.098+grit*detail*.149;
            lit+=half3(.052,.012,-.032)*smoothstep(.14,.45,broad);
        } else {
            lit*=.99+broad*.105+tuft*middle*.077+grit*detail*.17;
            lit+=half3(.056,.05,.034)*smoothstep(.32,.48,grit)*detail;
        }
        lit*=lerp(.925,1.02,smoothstep(.18,.52,shade));
    } else if(kind==14 || kind==15 || kind==16 || kind==27) {
        // Follow the dominant face of a bale, a timber, or a board.
        float2 face=abs(n.y)>.64?p.xz:float2(abs(n.x)>.64?p.z:p.x,p.y);
        if(kind==16 || kind==27) face=face.yx;
        float footprint=BandWidth(face);
        half fine=1-smoothstep(.011,.064,footprint);
        half wave=Soil(face*float2(1.72,4.16));
        face.y+=.036*wave+.012*sin(face.x*4.2+face.y*7);
        if(kind==14) {
            half fibre=Soil(face*float2(2.9,42));
            half straw=Soil(face*float2(8.3,89));
            lit*=.83+.29*wave+fine*(.32*(fibre-.5)+.24*(straw-.5));
            lit+=half3(.118,.082,.033)*fine*smoothstep(.77,.92,fibre);
        } else {
            half ring=sin(face.y*86+wave*11+sin(face.x*2.3+wave*3.5));
            half sliver=Soil(face*float2(.89,46));
            lit*=.895+.18*wave+fine*(.041*ring+.17*(sliver-.5));
            if(kind==16) {
                half glint=saturate(dot(r,normalize(float3(-.32,.36,.85))));
                lit+=half3(.19,.095,.092)*glint*glint*glint*rim;
                lit+=half3(.16,.045,.097)*rim*(.66+.27*sin(uv.y*.36+uv.x*.13));
            }
        }
    } else if(kind==17) { // Cut basalt, fine mineral inclusions
        float2 face=abs(n.y)>.7?uv:float2(p.x+p.z,p.y);
        float2 q=face*1.28;
        half block=Soil(q);
        half grit=Soil(q*16);
        half veins=1-smoothstep(.002,.027,abs(Soil(q*.67+block*.37)-.523));
        lit*=.83+.28*block+detail*.205*(grit-.5)-middle*.18*veins;
        lit+=half3(.117,.048,.025)*detail*smoothstep(.75,.91,grit);
        lit+=half3(.083,.028,.012)*(1-smoothstep(.04,1.9,max(p.y,0)))*rim;
    } else if(kind==18) { // Molten surface within an active lava field
        float2 q=uv*.94+float2(t*.216,t*.089);
        float rock=Soil(q+.68*Soil(q*1.41-t*.15));
        float fire=Soil(q*1.76+t*.21);
        lit=lerp(half3(.77,.113,.07),albedo,smoothstep(.07,.31,rock));
        lit=lerp(lit,half3(1,.88,.224),smoothstep(.59,.87,rock+.143*fire));
        lit+=half3(.07,.25,.095)*middle*(1-smoothstep(.012,.06,abs(fire-.5)));
    } else if(kind==19 || kind==20) { // Polished tiles, iced zones
        float2 light=p.xz+r.xz*(7.72-p.y)/max(.095,r.y);
        float2 d=abs(frac(light/float2(5,7)+.5)-.5)*float2(5,7);
        float soften=min(2,.216+BandWidth(light)*.63);
        half lamp=GroundStrip(d.x,.3,soften)*GroundStrip(d.y,2.3,soften);
        half wear=Soil(uv*1.32);
        lit*=.96+wear*.045;
        lit+=half3(.21,.23,.235)*lamp*(.57+wear*.56)*smoothstep(.06,.31,r.y);
        lit+=half3(.042,.063,.072)*rim*rim;
        if(kind==20) {
            float veins=Soil(uv*.87+.67*Soil(uv*1.39));
            lit+=half3(.117,.107,.082)*middle*GroundStrip(veins-.56,.023,.024);
        }
    } else if(kind==21) { // Coloured rail spill on the pinball table
        half wash=.59+.32*sin(uv.y*.45+uv.x*.16);
        lit+=lerp(half3(.02,.19,.32),half3(.26,.032,.196),
            smoothstep(-.63,.63,eye.x+uv.x*.024))*rim*wash;
        float2 cell=abs(frac(uv/3+.5)-.5)*3;
        lit+=half3(.11,.046,.224)*middle*exp2(-min(cell.x,cell.y)*5.3);
        lit+=detail*.04*GroundStrip(length(frac(uv*2)-.5)-.23,.018,.042);
    } else if(kind==22) { // Brushed cargo deck with chamfered access panels
        float2 d=abs(frac(uv*.25)-.5)*4;
        float bevel=max(max(d.x,d.y),(d.x+d.y-.43)*.684);
        float aa=max(.009,pixel*.65);
        half seam=GroundStrip(bevel-1.44,.016,aa);
        half side=GroundStrip(bevel-1.415,.012,aa);
        half fastener=length(d-1.23);
        lit*=.948+.082*Soil(uv*.607)+.108*detail*(Soil(uv*float2(41,2))-.5);
        lit+=middle*(.084*side-.159*seam-.242*GroundStrip(fastener,.057,aa)+
            .19*GroundStrip(fastener,.031,aa));
        lit+=half3(.021,.058,.11)*rim*rim;
    } else if(kind==23) { // Enamel and blue glass
        half band=1-smoothstep(.018,.14,abs(r.y-r.x*.21-.09));
        lit+=half3(.117,.211,.262)*(band+.53*rim)+.14*saturate(r.y);
    } else if(kind==24) { // Cloud bands and atmospheric scattering at the limb
        float2 q=n.xy*float2(4,6)+n.z*1.41;
        q.y+=sin(q.x*.94)*.66;
        float land=Soil(q+Soil(q*2.32));
        float cloud=Soil(q*float2(1.42,3.55)+float2(.008*t,0));
        lit=lerp(albedo,half3(.231,.717,.636),smoothstep(.54,.585,land));
        lit=lerp(lit,half3(.856,.971,1),smoothstep(.565,.726,cloud));
        lit*=.33+.72*smoothstep(-.59,.36,dot(n,half3(-.67,.65,-.37)));
        lit+=half3(.39,.68,.92)*rim*rim;
    } else if(kind==25) {
        lit=albedo*lerp(half3(.746,.854,1),half3(1,1,.968),smoothstep(-.88,.26,n.y-n.x*.31));
    } else if(kind==26) {
        half chase=.5+.5*sin(1.94*t+p.x*.57+p.z*.34+p.y*.26);
        lit=albedo*(.81+.25*chase)+.08*rim;
    }
    return lit;
}
#endif
