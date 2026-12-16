Texture2D Texture : register(t0);
sampler TextureSampler : register(s0);

float4 OutlineColor;

int Scale;

struct VertexShaderOutput 
{
  float4 Position : SV_Position;
  float4 Color : COLOR0;
  float2 TextureCoordinates : TEXCOORDS0;
};

float AlphaAt(float2 uv)
{
	if (uv.x < 0.0 || uv.y < 0.0 || uv.x > 1.0 || uv.y > 1.0) 
    return 0.0;

  return Texture.Sample(TextureSampler, uv).a;
}

float2 GetTexturePixelSize()
{
  uint width, height;
  Texture.GetDimensions(width, height);
  return 1.0f / float2(width, height);
}

float4 MainPS(VertexShaderOutput input) : SV_Target
{
  float2 uv = input.TextureCoordinates;

  float4 tex = Texture.Sample(TextureSampler, input.TextureCoordinates);

  float neighbour = 0.0f;
  for (int k = 1; k <= 2; k++)
  {
    if (k > Scale)
      break;

    float2 o = GetTexturePixelSize() * float(k);

    neighbour = max(neighbour, AlphaAt(uv + float2(o.x, 0.0)));
		neighbour = max(neighbour, AlphaAt(uv - float2(o.x, 0.0)));
		neighbour = max(neighbour, AlphaAt(uv + float2(0.0, o.y)));
		neighbour = max(neighbour, AlphaAt(uv - float2(0.0, o.y)));
  }

  float edge = step(0.5, neighbour) * (1.0 - step(0.5, tex.a));

  float4 result = lerp(tex, OutlineColor, edge);

  result.a = max(tex.a, edge * OutlineColor.a);

  return result * input.Color;
}


technique Outline
{
  pass P0
  {
    PixelShader = compile ps_6_0 MainPS();
  } 
}
