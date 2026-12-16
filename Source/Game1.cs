using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Opal;

namespace Shaders;

public class Game1 : Core
{
    private Wave wave;

    public Game1()
    {
      Content.RootDirectory = "Content";
      IsMouseVisible = true;
    }

    protected override void Initialize()
    {
      base.Initialize();
    }

    protected override void LoadContent()
    {
      base.LoadContent();

      wave = new Wave(new Vector2(100, 100), 10);
      wave.Position = new Vector2(250, 300);

    }

    protected override void Update(GameTime gameTime)
    {
#if !__IOS__
      if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
          Exit();
#endif
      base.Update(gameTime);

      wave.Update(gameTime);

      if (Core.Input.Keyboard.WasJustPressed(Keys.Space))
        wave.ApplyTension(20, new Vector2(50));

    }

    protected override void Draw(GameTime gameTime)
    {
      GraphicsDevice.Clear(Color.CornflowerBlue);

      wave.Draw(gameTime);

      base.Draw(gameTime);
    }
}
