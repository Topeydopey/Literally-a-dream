// The camera's picture as seen through sleepy eyes. Used by SleepyEyes.cs.
Shader "Hidden/SleepyEyes"
{
    HLSLINCLUDE
    #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
    #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

    float _EyesOpen; // 0 closed, 1 wide open
    float _EyesBlur; // Blur radius, as a part of the screen's height
    float _EyesGlare; // 0 none, 1 dazzled
    float4 _LidColor; // Light shining through the lids

    // Averages points spread evenly over a disc. Doing it twice, first wide and then narrow, hides the points.
    float3 BlurDisc(float2 uv, float radius)
    {
        const int count = 16;
        float2 size = radius * float2(_BlitTexture_TexelSize.x / _BlitTexture_TexelSize.y, 1.0);
        float3 sum = 0.0;
        for (int i = 0; i < count; i++)
        {
            float angle = i * 2.39996; // The golden angle, as in a sunflower
            float2 offset = float2(cos(angle), sin(angle)) * sqrt((i + 0.5) / count);
            sum += SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv + offset * size).rgb;
        }
        return sum / count;
    }

    float4 BlurFragment(Varyings input) : SV_Target
    {
        return float4(BlurDisc(input.texcoord, _EyesBlur), 1.0);
    }

    float4 EyesFragment(Varyings input) : SV_Target
    {
        float2 uv = input.texcoord;
        float3 sight = BlurDisc(uv, _EyesBlur * 0.4);
        sight = sight * (1.0 + _EyesGlare) + _EyesGlare * 0.12;
        sight *= lerp(0.45, 1.0, saturate(_EyesOpen * 1.5)); // Squinting lets in less light

        // The lids are curved and meet a little below the middle. The upper one moves the most.
        float x2 = (uv.x * 2.0 - 1.0) * (uv.x * 2.0 - 1.0);
        const float softness = 0.075; // They are far too close to the eye to look sharp
        float meeting = 0.40 + 0.07 * x2;
        float upper = meeting + lerp(-softness, 0.97 * (1.0 - 0.32 * x2), _EyesOpen);
        float lower = meeting - lerp(-softness, 0.72 * (1.0 - 0.20 * x2), _EyesOpen);
        float visible = (1.0 - smoothstep(upper - softness, upper + softness, uv.y))
            * smoothstep(lower - softness, lower + softness, uv.y);

        float2 fromMiddle = uv - float2(0.5, 0.55);
        float3 lid = _LidColor.rgb * saturate(1.0 - 1.8 * dot(fromMiddle, fromMiddle));

        return float4(lerp(lid, sight, visible), 1.0);
    }
    ENDHLSL

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }
        ZTest Always
        ZWrite Off
        Cull Off

        Pass
        {
            Name "Blur"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment BlurFragment
            ENDHLSL
        }

        Pass
        {
            Name "Eyes"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment EyesFragment
            ENDHLSL
        }
    }
}
