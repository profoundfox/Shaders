Texture2D Texture : register(t0);
sampler Sampler : register(s0);

struct VertexShaderOutput
{
  float4 Position : SV_Position;
  float4 Color : COLOR0;
  float2 TextureCoordinates : TEXCOORD0;
};

float4 MainPS(VertexShaderOutput input) : SV_TARGET
{
    if (input.TextureCoordinates.y < 0.05)
        return float4(0, 0, 0, 1);

    return float4(1.0, 0.498, 0.180, 1.0);
}

technique Wave
{
  pass P0
  {
    PixelShader = compile ps_6_0 MainPS();
  }
}
