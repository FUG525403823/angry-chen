Shader "Ac/RemixSky"
{
    Properties
    {
        _Top("Zenith", Color) = (.06,.48,.92,1)
        _Low("Horizon", Color) = (.79,.96,1,1)
        _Sun("Sun", Color) = (1, .93, .55,1)
        _Stars("Stars", Float) = 0
        _Map("Sky profile", Float) = 0
    }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" "RenderPipeline"="UniversalPipeline" }
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
            half4 _Top, _Low, _Sun;
            half _Stars, _Map;
            CBUFFER_END
            struct Varyings { float4 pos : SV_POSITION; float3 ray : TEXCOORD0; };
            Varyings vert(float4 pos : POSITION)
            {
                Varyings o;
                o.pos = TransformObjectToHClip(pos.xyz);
                o.ray = pos.xyz;
                return o;
            }
            float SkyHash(float2 p)
            {
                float3 q=frac(p.xyx*float3(.26,.109,.431));
                q+=dot(q,q.zxy+7.1);
                return frac(q.x*q.z+q.y);
            }
            float Clouds(float2 p)
            {
                float2 i=floor(p),f=frac(p);
                f=f*f*(3-2*f);
                return lerp(lerp(SkyHash(i),SkyHash(i+float2(1,0)),f.x),
                    lerp(SkyHash(i+float2(0,1)),SkyHash(i+1),f.x),f.y);
            }
            half4 frag(Varyings v) : SV_Target
            {
                float3 d = normalize(v.ray);
                float elevation = saturate(d.y*1.45);
                half3 sky = lerp(_Low.rgb, _Top.rgb, pow(elevation,.728));
                float sun = dot(d, normalize(float3(-.46,.39,.83)));
                float time=_Time.y;
                if(_Map<=2) {
                    float2 p=d.xz/(.092+max(0,d.y))*float2(1.45,2.6)+float2(.013*time,0);
                    float broad=Clouds(p);
                    float wisps=Clouds(p*2.32+broad*.68);
                    float edge=Clouds(p*4.21+wisps);
                    float w=.66*broad+.25*wisps+.09*edge;
                    half coverage=smoothstep(.046,.24,d.y);
                    half intensity=_Map==0?.41:_Map==1?.36:.69;
                    half3 base=_Map==0?half3(.937,.989,1):_Map==1?half3(.961,.494,.51):half3(.243,.092,.194);
                    sky=lerp(sky,base,smoothstep(.472,.793,w)*coverage*intensity);
                    sky+=_Sun.rgb*(.035*coverage)*(1-smoothstep(0,.083,abs(w-.542)));
                } else if(_Map>=4) {
                    float2 p=float2(dot(d,normalize(float3(.84,.39,.97))),d.y-.174*d.x+.185*d.z);
                    float belt=saturate(1-abs(p.y-.332)*2.42);
                    float nebula=Clouds(p*5.7)+.5*Clouds(p*14+.006*time);
                    sky+=(_Map==5?half3(.048,.076,.184):half3(.21,.069,.39))*
                        belt*belt*smoothstep(.26,1.32,nebula);
                }
                sky+=_Sun.rgb*(pow(saturate(sun),30)*.217+pow(saturate(sun),132)*.172);
                float radius=_Map==5?.9982:.9961;
                float aa=max(.000055,fwidth(sun)*.57);
                sky=lerp(sky,_Sun.rgb+half3(.018,.018,.07)*saturate((sun-radius)*260),
                    smoothstep(radius-aa,radius+aa,sun));
                if (_Stars > .01) {
                    float3 p=d*78;
                    float seed=frac(sin(dot(floor(p),float3(113.5,93.4,72.9)))*2611);
                    float3 q=frac(p)-.5;
                    float star=saturate(1-length(q)*4.8)*step(.903,seed);
                    float flicker=.82+.18*sin(seed*56+time*(.97+seed*.64));
                    sky+=star*_Stars*flicker*(1-smoothstep(radius-.0002,radius,sun));
                }
                return half4(sky,1);
            }
            ENDHLSL
        }
    }
}
