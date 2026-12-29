Shader "Forest/Facets"
{
    SubShader
    {
        Pass
        {
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct Output {
                float4 pos : SV_POSITION;
                float3 world : TEXCOORD0;
                fixed4 color : COLOR;
            };
            Output vert(float4 vertex : POSITION, fixed4 color : COLOR) {
                Output o;
                o.pos = UnityObjectToClipPos(vertex);
                o.world = mul(unity_ObjectToWorld, vertex).xyz;
                o.color = color;
                return o;
            }
            fixed4 frag(Output i) : SV_Target {
                float3 n = normalize(cross(ddy(i.world), ddx(i.world)));
                if (n.y < 0) n = -n;
                float light = saturate(dot(n, normalize(float3(-1, 1, -.4))));
                float3 tint = i.color.rgb * (.69 + .46 * light);
                if (abs(i.world.y) < .0001 && i.color.r > .7) {
                    float2 cell = i.world.xz - 2 * clamp(floor(i.world.xz / 2), -5, 4) - 1;
                    float2 q = cell - float2(.33,.14);
                    float2 s = float2(dot(q,float2(.92,.39)),dot(q,float2(-.39,.92)));
                    float shadow = 1 - smoothstep(.72,1.0,length(s * float2(1.15,1.85)));
                    float patch = sin(i.world.x*2.3)*sin(i.world.z*1.7);
                    tint *= (1 + .035*patch) * lerp(float3(1,1,1),float3(.53,.72,.65),shadow);
                }
                return fixed4(tint,1);
            }
            ENDCG
        }
    }
}
