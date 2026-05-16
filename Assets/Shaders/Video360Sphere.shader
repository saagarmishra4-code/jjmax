Shader "VRMovieTheater/Video360Sphere"
{
    Properties
    {
        _MainTex ("360 Video Texture", 2D) = "white" {}
        _Rotation ("Rotation", Range(0, 360)) = 0
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Background" }
        LOD 100
        Cull Front  // Render inside of sphere
        ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            sampler2D _MainTex;
            float _Rotation;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);

                // Flip UVs for inside viewing
                o.uv = v.uv;
                o.uv.x = 1 - o.uv.x;

                // Apply rotation
                float rotRad = _Rotation * 0.0174533; // Convert to radians
                float s = sin(rotRad);
                float c = cos(rotRad);
                float2 centered = o.uv - 0.5;
                o.uv.x = centered.x * c - centered.y * s + 0.5;
                o.uv.y = centered.x * s + centered.y * c + 0.5;

                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // Sample 360 video texture
                fixed4 col = tex2D(_MainTex, i.uv);
                return col;
            }
            ENDCG
        }
    }

    FallBack "Unlit/Texture"
}
