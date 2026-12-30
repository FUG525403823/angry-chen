Shader "Ac/RemixFlare"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent-10" }
        Pass
        {
            Name "Energy"
            Tags { "LightMode"="UniversalForwardOnly" }
            Cull Off
            ZWrite Off
            ZTest LEqual
            Blend One OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Vary {
                float4 clip : SV_POSITION;
                float4 uv : TEXCOORD0;
                half4 color : COLOR;
            };
            Vary Vert(float3 p : POSITION, float4 uv : TEXCOORD0, half4 color : COLOR)
            {
                Vary o;
                o.clip=TransformObjectToHClip(p);
                o.uv=uv;
                o.color=color;
                return o;
            }
            half4 Frag(Vary i) : SV_Target
            {
                float2 q=i.uv.xy;
                float mode=i.uv.z;
                float x=abs(q.x), y=abs(q.y);
                float aa=max(.002,fwidth(q.y)*.56);
                float alpha;
                if(mode<.5) {
                    // Both sides taper toward the very same straight centre axis.
                    float shoulder=saturate(1-x*x);
                    float width=.73*shoulder+.04;
                    alpha=(1-smoothstep(width-aa,width+aa,y))*smoothstep(0,.16,shoulder);
                } else if(mode<1.5) {
                    float v=saturate(1-y);
                    alpha=v*v*v*saturate(1-x*x);
                } else if(mode<2.5) {
                    float v=saturate(1-dot(q,q));
                    alpha=v*v*v;
                } else if(mode<3.5) {
                    // A narrow, soft-edged travelling front.
                    float d=abs(length(q)-.87);
                    alpha=1-smoothstep(.012,.12,d);
                } else if(mode<4.5) {
                    float v=saturate(1-y);
                    alpha=v*v;
                } else if(mode<5.5) {
                    float u=q.x*.5+.5;
                    float neck=.34+.62*smoothstep(0,.26,u);
                    float width=neck*(1-u*u)+.014;
                    float heat=saturate(1-y/width);
                    alpha=heat*(1.58-.72*heat)*smoothstep(0,.09,u)*(1-smoothstep(.8,1,u));
                } else {
                    float2 corner=max(abs(q)-.49,0);
                    float v=saturate(1-dot(corner,corner)*3.81);
                    alpha=v*v;
                }
                alpha*=i.color.a;
                // A modest additive component keeps the halo visible at night
                // while the coloured part stays legible against a bright sky.
                return half4(i.color.rgb*alpha,alpha*(1-i.uv.w));
            }
            ENDHLSL
        }
    }
    FallBack Off
}
