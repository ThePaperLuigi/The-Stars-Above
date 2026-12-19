sampler uImage0 : register(s0);
float uLamentOpacity;

float4 BlackAndWhitePixel(float2 coords : TEXCOORD0) : COLOR0
{
    float4 color = tex2D(uImage0, coords);
    float value = step(0.7f, dot(color.rgb, float3(0.2126f, 0.7152f, 0.0722f)));
    return float4(value, value, value, 1.0f);
}

float4 MonochromeReleasePixel(float2 coords : TEXCOORD0) : COLOR0
{
    float4 color = tex2D(uImage0, coords);
    float value = step(0.7f, dot(color.rgb, float3(0.2126f, 0.7152f, 0.0722f)));
    return float4(lerp(color.rgb, value.xxx, uLamentOpacity), color.a);
}

technique LamentMournDespair
{
    pass BlackAndWhite
    {
        PixelShader = compile ps_2_0 BlackAndWhitePixel();
    }

    pass MonochromeRelease
    {
        PixelShader = compile ps_2_0 MonochromeReleasePixel();
    }
}
