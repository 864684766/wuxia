using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using WyjhlPixel.Core;
using WyjhlPixel.Core.Input;
using WyjhlPixel.Core.Scenes;
using WyjhlPixel.Game.Scenes.Gameplay;

namespace WyjhlPixel.Game;

public class Game1 : PixelGameBase
{
    private Texture2D _pixel = null!;
    private readonly InputState _input = new();
    private readonly SceneStack _scenes = new();

    public Game1()
    {
        Window.Title = "Wyjhl Pixel (Game)";
    }

    protected override void LoadContent()
    {
        base.LoadContent();

        _pixel = new Texture2D(GraphicsDevice, 1, 1, false, SurfaceFormat.Color);
        _pixel.SetData(new[] { Color.White });

        _scenes.Replace(new GameplayScene(this, _input, _pixel));
    }

    protected override void Update(GameTime gameTime)
    {
        _input.Update();

        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed
            || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        _scenes.Current?.Update(gameTime);
        base.Update(gameTime);
    }

    protected override void DrawScene(GameTime gameTime)
    {
        var scene = _scenes.Current;
        if (scene is null) return;

        scene.DrawWorld(gameTime, SpriteBatch);
        scene.DrawUi(gameTime, SpriteBatch);
    }
}
