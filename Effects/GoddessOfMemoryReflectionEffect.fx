sampler uTerrain : register(s0);
sampler uActors : register(s1);
float3 uFloorDistance;
float3 uMirrorX;
float3 uMirrorY;
float2 uBlurStep;
float uIntensity;

static const float gaussian[3][3] =
{
    { 0.075, 0.124, 0.075 },
    { 0.124, 0.204, 0.124 },
    { 0.075, 0.124, 0.075 }
};

float3 SampleArena(float2 coords)
{
    float2 inside = step(0.0, coords) * step(coords, 1.0);
    float4 samplePosition = float4(saturate(coords), 0.0, 0.0);
    float4 actors = tex2Dlod(uActors, samplePosition) * inside.x * inside.y;
    return actors.rgb + tex2Dlod(uTerrain, samplePosition).rgb * (1.0 - actors.a);
}

float4 GoddessOfMemoryReflection(float2 coords : TEXCOORD0) : COLOR0
{
    float3 homogeneousCoords = float3(coords, 1.0);
    float3 scenery = tex2D(uTerrain, coords).rgb;

    [branch]
    if (dot(homogeneousCoords, uFloorDistance) >= 0.0 && uIntensity > 0.0)
    {
        float2 reflectedCoords = float2(dot(homogeneousCoords, uMirrorX), dot(homogeneousCoords, uMirrorY));
        float3 reflectedColor = 0.0;
        [unroll]
        for (int x = 0; x < 3; x++)
        {
            [unroll]
            for (int y = 0; y < 3; y++)
            {
                reflectedColor += SampleArena(reflectedCoords + float2(x - 1, y - 1) * uBlurStep) * gaussian[x][y];
            }
        }

        scenery = lerp(scenery, reflectedColor * float3(0.2, 0.3, 0.6), uIntensity);
    }

    float4 actors = tex2D(uActors, coords);
    return float4(actors.rgb + scenery * (1.0 - actors.a), 1.0);
}

technique GoddessOfMemory
{
    pass Reflection
    {
        PixelShader = compile ps_3_0 GoddessOfMemoryReflection();
    }
}
