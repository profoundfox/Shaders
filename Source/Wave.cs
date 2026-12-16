using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Opal;

namespace Shaders;

public class Wave
{
  public Texture2D Internal { get; private set; }

  public Effect Effect { get; private set; }
  
  public Vector2 Size { get; }

  // Shall not affect the wave outcome!
  public Vector2 Position { get; set; }
  
  public int PointAmount { get; }
  public WavePoint[] Points { get; }

  private float _spaceBetweenPoints;

  public Wave(Vector2 size, int pointAmount)
  {
    Size = size;
    PointAmount = pointAmount;
    Points = new WavePoint[PointAmount];
    
    _spaceBetweenPoints = Size.X / PointAmount;

    Points[0] = new WavePoint(Vector2.Zero);
    for (int i = 1; i < PointAmount; i++)
    {
      var prevPointPos = Points[i - 1];
      Points[i] = new WavePoint(new Vector2(prevPointPos.Position.X + _spaceBetweenPoints, 0));
    }

    Internal = new Texture2D(Core.Instance.GraphicsDevice, 1, 1);
    Internal.SetData(new[] { Color.White });

    Effect = Core.Instance.Content.Load<Effect>("Wave");
  }
    

  public void ApplyTension(int force, Vector2 epicenter)
  {
    for (int i = 0; i < Points.Length - 1; i++)
    {
      var currentPoint = Points[i];
      var nextPoint = Points[i + 1];

      if (currentPoint.Position.X < epicenter.X && nextPoint.Position.X > epicenter.X)
      {
        applyDampening(i, force);

        var previous = i - 1;
        var next = i + 1;

        applyDampeningLeft(previous, force / 2);
        applyDampeningRight(next, force / 2);

        return;
      }
    }
  }

  private void applyDampening(int index, float force)
  {
    if (force < 0.5f)
      return;

    Points[index].ApplyTension(force);
  }

  public void applyDampeningLeft(int index, float force)
  {
    applyDampening(index, force);
    var previous = index - 1;
    
    if (previous >= 0 && previous < Points.Length)
      applyDampeningLeft(previous, force /= 2);
  }

  public void applyDampeningRight(int index, float force)
  {
    applyDampening(index, force);
    var next = index + 1;

    if (next >= 0 && next < Points.Length)
      applyDampeningRight(next, force /= 2);
  }


  public void Update(GameTime gameTime)
  {
    for (int i = 0; i < Points.Length; i++)
      Points[i].Update(gameTime);

    if (Core.Input.Keyboard.WasJustPressed(Microsoft.Xna.Framework.Input.Keys.R))
    {
      for (int i = 0; i < Points.Length; i++)
        Points[i].ResetTension();
    }
  }

  public void Draw(GameTime gameTime)
  {
    Core.Resources.SpriteBatch.Begin(samplerState: SamplerState.PointClamp);
    
    for (int i = 0; i < Points.Length; i++)
    {
      var point = Points[i];

      Vector2 scale = new Vector2(10);

      Core.Resources.SpriteBatch.Draw(Internal, Position + point.Position * scale, null, Color.White, 0f, Vector2.Zero, scale, SpriteEffects.None, 0);
    }

    Core.Resources.SpriteBatch.End();
  }
}
