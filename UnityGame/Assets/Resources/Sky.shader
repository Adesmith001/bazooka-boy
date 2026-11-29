Shader "BlastPuzzle/Sky"
{
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Opaque" }
        Cull Off ZWrite Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct Input { float4 vertex:POSITION; float2 uv:TEXCOORD0; };
            struct Output { float4 vertex:SV_POSITION; float2 uv:TEXCOORD0; };
            Output vert(Input input) { Output output; output.vertex=UnityObjectToClipPos(input.vertex); output.uv=input.uv; return output; }
            fixed4 frag(Output input):SV_Target { return lerp(fixed4(.84,1,.96,1),fixed4(.286,.686,.965,1),input.uv.y); }
            ENDCG
        }
    }
}
