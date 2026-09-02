Shader "Custom/BoardTestShader"
{
    Properties
    {
        [MainColor] _BaseColor("Base Color", Color) = (1, 1, 1, 1)
        [MainTexture] _BaseMap("Base Map", 2D) = "white" {}
        _NAgonal("n-Agonal", int) = 2
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                float2 coordinate : TEXCOORD1;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float2 coordinate : TEXCOORD1;
            };

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);
            float _NAgonal;

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                float4 _BaseMap_ST;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = IN.uv;
                OUT.coordinate = IN.coordinate;
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                int nagonal = _NAgonal;

                half4 color = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, IN.uv) * _BaseColor;

                float2 localCoordinate = IN.uv;
                int2 localCoordinateInt = floor(IN.uv);

                float partialSum = IN.coordinate.x;
                int partialSumInt = round(partialSum);

                int sum = localCoordinateInt.x + localCoordinate.y + partialSumInt;
                int parity = sum % nagonal;
                float brightness = float(parity) / float(nagonal);

                return color * brightness;
            }
            ENDHLSL
        }
    }
}
