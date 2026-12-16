using System;
using Microsoft.Xna.Framework;

namespace Shaders;

public record struct WavePoint
{
  public Vector2 Position { get; private set; }

  private Vector2 _initialPosition;
  private Vector2 _targetPosition;
 
  public WavePoint(Vector2 position)
  {
    _initialPosition = position;
    Position = position;
    //_targetPosition = position;
  }

  public void ApplyTension(float tension)
  {
    _targetPosition = new Vector2(Position.X, Position.Y + tension);
    Console.WriteLine($"Target: {_targetPosition.ToString()}, Current: {Position.ToString()}");
  }

  public void ResetTension()
  {
    _targetPosition = _initialPosition;
  }

  public void Update(GameTime gameTime)
  {
    Position = Vector2.Lerp(Position, _targetPosition, 0.1f);
  }

}
