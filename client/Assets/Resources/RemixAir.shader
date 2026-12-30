Shader "Ac/RemixAir"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent-35" }
        Pass
        {
            Tags { "LightMode"="UniversalForwardOnly" }
            ZTest LEqual
            ZWrite Off
            Cull Off
            Blend One OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float _Climate, _Breeze;
            CBUFFER_END
            struct Vary {
                float4 clip : SV_POSITION;
                float2 xy : TEXCOORD0;
                half4 tint : COLOR;
            };
            // The Y coordinate stores a phase. Each particle wraps in its own
            // local column at zero opacity. No postprocessing or depth texture.
            Vary vert(float3 p:POSITION, float4 uv:TEXCOORD0, half4 tint:COLOR)
            {
                float m=_Climate;
                float t=_Breeze, seed=uv.w, size=uv.z;
                float rate=m==2?.126:m==3?.18:m==1?.087:.054;
                float u=frac(p.y+t*rate*(.6+seed*.95));
                float phase=seed*96+t*(.68+seed);
                float2 offset=float2(sin(phase),cos(phase*.59));
                float2 dim=float2(1,1);
                float rot=0;
                if(m==0) {
                    p.y=.17+3.66*u+sin(phase)*.13;
                    p.xz+=offset+float2(1,.44)*(u-.5)*7;
                } else if(m==1) {
                    p.y=11*(1-u);
                    p.xz+=offset*1.24;
                    dim=float2(.76,.37+.25*sin(phase*2.7));
                    rot=phase*2.2;
                } else if(m==2) {
                    p.y=.01+10*u*u;
                    p.xz+=offset*.58+float2(.29,1.23)*u;
                    dim=float2(.86,1.07+.87*u);
                    rot=sin(phase)*.33;
                } else if(m==3) {
                    p.y=.02+u*(.29+seed);
                    p.xz+=offset*.13;
                } else if(m==4) {
                    p.y=.21+5*u;
                    dim=float2(.68,.68);
                    rot=.785;
                } else {
                    p.y=.37+11*seed+sin(phase*.72)*.47;
                    p.xz+=offset*.61+float2(1.8,.48)*u;
                }
                float2 q=uv.xy*size*dim;
                float c=cos(rot),s=sin(rot);
                float3 v=TransformWorldToView(TransformObjectToWorld(p));
                float range=length(v);
                float visibility=smoothstep(1.68,5.4,range)*(1-smoothstep(21,53,range));
                float fade=smoothstep(0,.16,u)*(1-smoothstep(.77,1,u));
                v.xy+=float2(c*q.x-s*q.y,s*q.x+c*q.y);
                Vary o;
                o.clip=mul(UNITY_MATRIX_P,float4(v,1));
                o.xy=uv.xy;
                o.tint=half4(tint.rgb,fade*visibility*(.63+.27*seed));
                return o;
            }
            half4 frag(Vary i):SV_Target
            {
                float2 q=abs(i.xy);
                half r=dot(q,q);
                half halo=saturate(1-r);
                half core=saturate(1-6*r);
                half a=halo*halo*.24+core*.79;
                half absorb=.41;
                if(_Climate==1 || _Climate==4) {
                    a=(1-smoothstep(.56,1,max(q.x,q.y)))*(_Climate==1?.88:.63);
                    absorb=_Climate==1?.9:.48;
                }
                a*=i.tint.a;
                return half4(i.tint.rgb*a,a*absorb);
            }
            ENDHLSL
        }
    }
    FallBack Off
}
