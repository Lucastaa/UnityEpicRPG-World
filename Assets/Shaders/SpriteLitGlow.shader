// Sprite nhận ánh sáng 2D như Sprite-Lit-Default, cộng thêm phần tự phát sáng cho những pixel có màu gần Key Color.
// Phần tự phát sáng vượt Threshold của Bloom thì sẽ lóa.
Shader "UnityEpicRPG/Sprite Lit Glow"
{
    Properties
    {
        [MainTexture] _MainTex("Diffuse", 2D) = "white" {}
        [HideInInspector] _MaskTex("Mask", 2D) = "white" {}
        [HDR] _GlowColor("Glow Color (HDR)", Color) = (1,1,1,1)
        _KeyColor("Key Color (mau pixel se phat sang)", Color) = (1,1,1,1)
        _KeyRange("Key Range (2 = moi pixel)", Range(0, 2)) = 2
        [HDR] _GlowColorB("Glow Color B (HDR)", Color) = (0,0,0,1)
        _KeyColorB("Key Color B", Color) = (0,0,0,1)
        _KeyRangeB("Key Range B (0 = tat)", Range(0, 2)) = 0
        [Header(Co sat loi di)]
        [HDR] _PathGlowColor("Path Glow Color (HDR)", Color) = (0,0,0,1)
        _PathMask("Path Mask (Tools > Loi Di Sang)", 2D) = "black" {}
        _PathRect("Path Rect (x, y, rong, cao)", Vector) = (0,0,1,1)
        [HideInInspector] _Color("Tint", Color) = (1,1,1,1)
    }

    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" }

        Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass
        {
            Tags { "LightMode" = "Universal2D" }

            HLSLPROGRAM
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"

            #pragma vertex Vert
            #pragma fragment Frag

            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/ShapeLightShared.hlsl"

            #pragma multi_compile_instancing
            #pragma multi_compile _ SKINNED_SPRITE

            struct Attributes
            {
                float3 positionOS   : POSITION;
                float4 color        : COLOR;
                float2 uv           : TEXCOORD0;
                UNITY_SKINNED_VERTEX_INPUTS
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4  positionCS  : SV_POSITION;
                half4   color       : COLOR;
                float2  uv          : TEXCOORD0;
                half2   lightingUV  : TEXCOORD1;
                float2  positionWS  : TEXCOORD2;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/LightingUtility.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            TEXTURE2D(_MaskTex);
            SAMPLER(sampler_MaskTex);
            TEXTURE2D(_PathMask);
            SAMPLER(sampler_PathMask);

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                half4 _GlowColor;
                half4 _KeyColor;
                half4 _GlowColorB;
                half4 _KeyColorB;
                half _KeyRange;
                half _KeyRangeB;
                half4 _PathGlowColor;
                float4 _PathRect;
            CBUFFER_END

            #if USE_SHAPE_LIGHT_TYPE_0
            SHAPE_LIGHT(0)
            #endif
            #if USE_SHAPE_LIGHT_TYPE_1
            SHAPE_LIGHT(1)
            #endif
            #if USE_SHAPE_LIGHT_TYPE_2
            SHAPE_LIGHT(2)
            #endif
            #if USE_SHAPE_LIGHT_TYPE_3
            SHAPE_LIGHT(3)
            #endif

            Varyings Vert(Attributes v)
            {
                Varyings o = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                UNITY_SKINNED_VERTEX_COMPUTE(v);

                SetUpSpriteInstanceProperties();
                v.positionOS = UnityFlipSprite(v.positionOS, unity_SpriteProps.xy);
                o.positionCS = TransformObjectToHClip(v.positionOS);
                o.positionWS = TransformObjectToWorld(v.positionOS).xy;
                o.uv = v.uv;
                o.lightingUV = half2(ComputeScreenPos(o.positionCS / o.positionCS.w).xy);
                o.color = v.color * _Color * unity_SpriteColor;
                return o;
            }

            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/CombinedShapeLightShared.hlsl"

            half KeyMask(half3 srgb, half3 keyLinear, half range)
            {
                half dist = distance(srgb, LinearToSRGB(keyLinear));
                return range > 0 ? 1.0h - smoothstep(range * 0.7h, range, dist) : 0.0h;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                const half4 tex = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv);
                const half4 main = i.color * tex;
                const half4 mask = SAMPLE_TEXTURE2D(_MaskTex, sampler_MaskTex, i.uv);

                SurfaceData2D surfaceData;
                InputData2D inputData;
                InitializeSurfaceData(main.rgb, main.a, mask, surfaceData);
                InitializeInputData(i.uv, i.lightingUV, inputData);
                half4 lit = CombinedShapeLightShared(surfaceData, inputData);

                // So màu trong không gian sRGB để khớp với màu nhìn thấy trong file ảnh.
                const half3 srgb = LinearToSRGB(tex.rgb);
                lit.rgb += main.rgb * (_GlowColor.rgb * KeyMask(srgb, _KeyColor.rgb, _KeyRange)
                                     + _GlowColorB.rgb * KeyMask(srgb, _KeyColorB.rgb, _KeyRangeB));

                // Chỉ pixel xanh lá (cỏ) mới sáng theo lối đi; đất, đá, nước giữ nguyên.
                const half path = SAMPLE_TEXTURE2D(_PathMask, sampler_PathMask, (i.positionWS - _PathRect.xy) / _PathRect.zw).r;
                const half grass = smoothstep(0.15h, 0.35h, srgb.g - max(srgb.r, srgb.b));
                // Ngọn cỏ xanh nhạt sáng hơn nền cỏ, để giữ được vân cỏ.
                const half tip = lerp(0.35h, 1.0h, smoothstep(0.32h, 0.45h, srgb.r));
                lit.rgb += main.rgb * _PathGlowColor.rgb * (path * grass * tip);
                return lit;
            }
            ENDHLSL
        }
    }

    Fallback "Universal Render Pipeline/2D/Sprite-Lit-Default"
}
