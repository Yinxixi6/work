Shader "Unlit/PS1Style"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}   // Ensure correct syntax for texture declaration
        _TintColor ("Tint Color", Color) = (1,1,1,1)  // Proper syntax for color properties
        _PixelationAmount ("Pixelation Amount", Range(1, 1000)) = 128 // New property to control pixelation
        _JitterAmount ("Jitter Amount", Range(1, 200)) = 100          // Controls vertex jitter intensity
        _Blockiness ("Blockiness", Range(1, 100)) = 10                // Controls how blocky the model is

    }

    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 100

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            // make fog work
            #pragma multi_compile_fog

            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                UNITY_FOG_COORDS(1)
                float4 pos : SV_POSITION;
};

             // Shader properties
            sampler2D _MainTex;
            float4 _TintColor;
            float _PixelationAmount; // Pixelation control
            float _JitterAmount; // Jitter control
            float _Blockiness; // Blockiness control


            // Vertex shader
            v2f vert(appdata v)
            {
                v2f o;


                // Apply blockiness (snap the vertex positions in object space)
                float3 blockyPosition = floor(v.vertex.xyz * _Blockiness) / _Blockiness;
    
                // Transform the vertex position into clip space
                o.pos = UnityObjectToClipPos(v.vertex);

                // Apply jitter (simulate PS1 affine texture warping) with adjustable jitter amount
                o.pos.xy = floor(o.pos.xy * _JitterAmount) / _JitterAmount; // Jitter based on slider

                // Pass UV coordinates to the fragment shader
                o.uv = v.uv;
                return o;
}

             // Fragment shader
            fixed4 frag(v2f i) : SV_Target
            {
                // Quantize UVs to create pixelation (lower resolution texture sampling)
                float2 pixelatedUV = floor(i.uv * _PixelationAmount) / _PixelationAmount;

                // Sample the pixelated texture
                fixed4 texColor = tex2D(_MainTex, pixelatedUV);

                // Tint the texture
                texColor *= _TintColor;

                // Apply dithering effect (simulate lower color depth)
                //texColor.rgb = floor(texColor.rgb * 4.0) / 4.0;

                return texColor;
            }
            ENDCG
        }
    }
}
