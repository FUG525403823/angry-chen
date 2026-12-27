Shader "Ac/RemixInk"
{
    Properties
    {
        [MainColor] _BaseColor("Tint", Color) = (1, 1, 1, 1)
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }
        Cull Back
        ZWrite On

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        CBUFFER_START(UnityPerMaterial)
            half4 _BaseColor;
        CBUFFER_END
        // All overlapping pieces use the same screen-space mask. A close
        // boss stays readable without opaque inner geometry filling the view.
        void CloseCoverage(float2 pixel)
        {
            if (_BaseColor.a < 1)
            {
                float2 p = floor(pixel);
                float threshold = frac(52.982 * frac(dot(p, float2(.06711056, .00583715))));
                clip(_BaseColor.a - threshold);
            }
        }
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForwardOnly" }
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex SheepVertex
            #pragma fragment SheepFragment
            #pragma multi_compile_instancing
            #pragma multi_compile_fog
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                half4 color : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                half3 normalWS : TEXCOORD1;
                half4 color : COLOR;
                half fogFactor : TEXCOORD2;
                #if defined(_MAIN_LIGHT_SHADOWS_SCREEN)
                    float4 screenShadowCoord : TEXCOORD3;
                #endif
                UNITY_VERTEX_INPUT_INSTANCE_ID
                UNITY_VERTEX_OUTPUT_STEREO
            };
            Varyings SheepVertex(Attributes input)
            {
                Varyings output = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                VertexPositionInputs position = GetVertexPositionInputs(input.positionOS.xyz);
                output.positionCS = position.positionCS;
                output.positionWS = position.positionWS;
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.color = input.color;
                output.fogFactor = ComputeFogFactor(position.positionCS.z);
                #if defined(_MAIN_LIGHT_SHADOWS_SCREEN)
                    output.screenShadowCoord = ComputeScreenPos(position.positionCS);
                #endif
                return output;
            }
            half4 SheepFragment(Varyings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                CloseCoverage(input.positionCS.xy);
                half3 normalWS = NormalizeNormalPerPixel(input.normalWS);
                #if defined(_MAIN_LIGHT_SHADOWS_SCREEN)
                    float4 shadowCoord = input.screenShadowCoord;
                #else
                    float4 shadowCoord = TransformWorldToShadowCoord(input.positionWS);
                #endif
                Light mainLight = GetMainLight(shadowCoord, input.positionWS, half4(1, 1, 1, 1));
                half diffuse = saturate(dot(normalWS, mainLight.direction));
                half sun = mainLight.shadowAttenuation * mainLight.distanceAttenuation;
                half band = smoothstep(.08, .20, diffuse) * .23 + smoothstep(.55,.85,diffuse) * .12;
                half3 lighting = max(half3(.28,.28,.34), SampleSH(normalWS)) +
                    mainLight.color * (.06 + band) * sun;
                half3 albedo = input.color.rgb * _BaseColor.rgb;
                half3 eye = GetWorldSpaceNormalizeViewDir(input.positionWS);
                half rim = pow(saturate(1-dot(normalWS, eye)), 4) * saturate(normalWS.y + .45);
                half3 lit = albedo * lighting + rim * .12 * mainLight.color;
                half3 col = lerp(albedo, lit, input.color.a);
                return half4(MixFog(col, input.fogFactor), 1);
            }
            ENDHLSL
        }

        // Keep world shadows stable when a nearby actor fades for one camera.
        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            ZTest LEqual
            ColorMask 0
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex ShadowPassVertex
            #pragma fragment ShadowPassFragment
            #pragma multi_compile_instancing
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            // Shadows.hlsl uses LerpWhiteTo from CommonMaterial in URP 14.
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/CommonMaterial.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/ShadowCasterPass.hlsl"
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ColorMask R
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex DepthOnlyVertex
            #pragma fragment InkDepth
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/Shaders/DepthOnlyPass.hlsl"
            half InkDepth(Varyings input) : SV_TARGET
            {
                CloseCoverage(input.positionCS.xy);
                return DepthOnlyFragment(input);
            }
            ENDHLSL
        }
    }
    FallBack Off
}
