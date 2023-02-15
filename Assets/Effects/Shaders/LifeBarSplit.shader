Shader "UI/LifeBarSplit"
{
	Properties
	{
		_MainTex("Texture", 2D) = "white" {}
		PerSplitWidth("分割宽度：",Range(0, 100)) = 10
		Width("宽度：",Range(0, 1)) = 1
		SplitColor("分隔条颜色",Color)=(0,0,0,1)
	}
	SubShader
	{
		// No culling or depth
		Cull Off
		ZWrite Off
		ZTest Off
		Blend SrcAlpha OneMinusSrcAlpha
 
		Tags
	{
		"Queue" = "Transparent"
		"IgnoreProjector" = "True"
		"RenderType" = "Transparent"
		"PreviewType" = "Plane"
		"CanUseSpriteAtlas" = "True"
	}
 
 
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
 
			v2f vert (appdata v)
			{
				v2f o;
				o.vertex = UnityObjectToClipPos(v.vertex);
				o.uv = v.uv;
				return o;
			}
			
			sampler2D _MainTex;
			float PerSplitWidth;
			float Width;
			half4 SplitColor;
 
			fixed4 frag (v2f i) : SV_Target
			{
				fixed4 col = tex2D(_MainTex, i.uv);
				float x = i.uv.x * 100;
				if (x%PerSplitWidth < Width)
				{
					col = SplitColor;
				}
				else
				{
					col = 0;
				}
				return col;
			}
			ENDCG
		}
	}
}