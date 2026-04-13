Shader "samekoro/GlassLiquidShader"
{
    Properties
    {
        _GradientTex ("Gradient Texture", 2D) = "white" {}

        _FillAmount ("Fill Amount", Range(-0.01, 1)) = 0.009

        _MeshMinY ("Mesh Min Y", Range(-100,0)) = -1
        _MeshMaxY ("Mesh Max Y", Range(0,100)) = 1
    }

    SubShader
    {
        Tags
        {
            "RenderType"="Transparent" "Queue"="Transparent"
        }
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _GradientTex;
            
            float _FillAmount;
            
            float _MeshMinY;
            float _MeshMaxY;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float localY : TEXCOORD1; // ローカル座標のY値を渡す
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                // 正規化
                o.localY = (v.vertex.y - _MeshMinY) / (_MeshMaxY - _MeshMinY);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                // FillAmountより上は描画しない
                if (i.localY > _FillAmount) discard;

                // localYをグラデーションテクスチャのUVに変換
                // FillAmount内での相対位置でサンプリング
                float gradientU = i.localY / _FillAmount;
                fixed4 col = tex2D(_GradientTex, float2(0, gradientU));

                return col;
            }
            ENDCG
        }
    }
}