Shader "UI/OutlineOnly"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _OutlineColor ("Outline Color", Color) = (1,1,0,1)
        _OutlineSize ("Outline Size", Range(0, 5)) = 1
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" "CanUseSpriteAtlas"="True" }
        Lighting Off
        ZWrite Off
        Cull Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            Name "OUTLINE"
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float4 _OutlineColor;
            float _OutlineSize;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                return o;
            }

            float4 frag (v2f i) : SV_Target
            {
                float2 uv = i.uv;
                float4 mainCol = tex2D(_MainTex, uv);

                // Outline detection based on alpha
                float alpha = mainCol.a;
                float outline = 0.0;

                float offset = _OutlineSize / 512.0; // scale for UI res

                // sample alpha around the pixel
                float a1 = tex2D(_MainTex, uv + float2(offset, 0)).a;
                float a2 = tex2D(_MainTex, uv - float2(offset, 0)).a;
                float a3 = tex2D(_MainTex, uv + float2(0, offset)).a;
                float a4 = tex2D(_MainTex, uv - float2(0, offset)).a;

                outline = step(0.1, (a1 + a2 + a3 + a4) / 4.0 - alpha);

                // if this pixel is outline region but not filled region
                float4 col = lerp(_OutlineColor, mainCol, alpha);
                col.a = max(alpha, outline * _OutlineColor.a);
                return col;
            }
            ENDCG
        }
    }
}