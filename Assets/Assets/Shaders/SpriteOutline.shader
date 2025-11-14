Shader "Sprites/Outline"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _OutlineColor ("Outline Color", Color) = (0,1,1,1)
        _OutlineSize ("Outline Size", Range(0,10)) = 1
    }

    SubShader
    {
        Tags
        { 
            "Queue"="Transparent" 
            "IgnoreProjector"="True" 
            "RenderType"="Transparent" 
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }

        Cull Off
        Lighting Off
        ZWrite Off
        Blend One OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
                float4 color : COLOR;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float4 _MainTex_TexelSize;
            fixed4 _Color;
            fixed4 _OutlineColor;
            float _OutlineSize;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.color = v.color * _Color;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 col = tex2D(_MainTex, i.uv);
                
                // Sample 8 directions for outline
                float outline = 0;
                float2 pixelSize = _MainTex_TexelSize.xy * _OutlineSize;
                
                outline += tex2D(_MainTex, i.uv + float2(pixelSize.x, 0)).a;
                outline += tex2D(_MainTex, i.uv + float2(-pixelSize.x, 0)).a;
                outline += tex2D(_MainTex, i.uv + float2(0, pixelSize.y)).a;
                outline += tex2D(_MainTex, i.uv + float2(0, -pixelSize.y)).a;
                outline += tex2D(_MainTex, i.uv + float2(pixelSize.x, pixelSize.y)).a;
                outline += tex2D(_MainTex, i.uv + float2(-pixelSize.x, pixelSize.y)).a;
                outline += tex2D(_MainTex, i.uv + float2(pixelSize.x, -pixelSize.y)).a;
                outline += tex2D(_MainTex, i.uv + float2(-pixelSize.x, -pixelSize.y)).a;
                
                outline = step(0.1, outline) * (1 - col.a);
                
                fixed4 outlineCol = _OutlineColor * outline;
                fixed4 finalCol = lerp(outlineCol, col, col.a);
                
                finalCol.rgb *= finalCol.a;
                return finalCol * i.color;
            }
            ENDCG
        }
    }
}