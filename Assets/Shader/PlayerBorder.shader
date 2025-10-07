Shader "Sprites/PreciseOutlineFixed"
{
    Properties
    {
        _MainTex ("Sprite Texture", 2D) = "white" {}
        _OutlineColor ("Outline Color", Color) = (1,0.5,0,1)
        _Thickness ("Outline Thickness", Float) = 1
    }
    SubShader
    {
        Tags { "Queue"="Overlay" "RenderType"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        ZWrite Off
        Lighting Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _OutlineColor;
            float _Thickness;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float alpha = tex2D(_MainTex, i.uv).a;

                if (alpha == 0)
                    discard;

                float2 texelSize = _Thickness * float2(ddx(i.uv.x), ddy(i.uv.y));

                float alphaUp = tex2D(_MainTex, i.uv + float2(0, texelSize.y)).a;
                float alphaDown = tex2D(_MainTex, i.uv + float2(0, -texelSize.y)).a;
                float alphaLeft = tex2D(_MainTex, i.uv + float2(-texelSize.x, 0)).a;
                float alphaRight = tex2D(_MainTex, i.uv + float2(texelSize.x, 0)).a;

                float outlineMask = 0;
                outlineMask += step(0.01, alphaUp);
                outlineMask += step(0.01, alphaDown);
                outlineMask += step(0.01, alphaLeft);
                outlineMask += step(0.01, alphaRight);

                if (outlineMask < 4)
                {
                    return _OutlineColor;
                }

                return fixed4(0, 0, 0, 0);

            }
            ENDCG
        }
    }
}
