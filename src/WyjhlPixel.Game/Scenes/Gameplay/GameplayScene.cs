using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using WyjhlPixel.Core;
using WyjhlPixel.Core.Input;
using WyjhlPixel.Core.Scenes;
using WyjhlPixel.Core.UI;

namespace WyjhlPixel.Game.Scenes.Gameplay;

public sealed class GameplayScene : IScene
{
    private readonly PixelGameBase _game;
    private readonly InputState _input;
    private readonly Texture2D _pixel;

    private float _t;
    private bool _paused;

    public GameplayScene(PixelGameBase game, InputState input, Texture2D pixel)
    {
        _game = game;
        _input = input;
        _pixel = pixel;
    }

    public void OnEnter() { }
    public void OnExit() { }

    public void Update(GameTime gameTime)
    {
        if (_input.IsKeyPressed(Keys.P))
            _paused = !_paused;

        if (!_paused)
            _t += (float)gameTime.ElapsedGameTime.TotalSeconds;
    }

    public void DrawWorld(GameTime gameTime, SpriteBatch spriteBatch)
    {
        int cx = _game.InternalWidth / 2;
        int cy = _game.InternalHeight / 2;

        int x = cx + (int)(Math.Cos(_t * 2f) * 40) - 8;
        int y = cy + (int)(Math.Sin(_t * 2f) * 24) - 8;

        // World：示例方块（像素清晰）
        spriteBatch.Begin(samplerState: SamplerState.PointClamp);
        spriteBatch.Draw(_pixel, new Rectangle(x, y, 16, 16), new Color(120, 200, 255));
        spriteBatch.End();
    }

    public void DrawUi(GameTime gameTime, SpriteBatch spriteBatch)
    {
        var mouse = _game.GetLogicalMousePosition();
        var btn = new Rectangle(8, 8, 92, 18);
        bool hover = mouse is { } m && btn.Contains(m);

        if (hover && _input.LeftClicked)
            _paused = !_paused;

        spriteBatch.Begin(samplerState: SamplerState.PointClamp);

        // 顶部栏（不依赖字体，先用色块表达 UI 结构）
        UiPrimitives.FillRect(spriteBatch, _pixel, new Rectangle(0, 0, _game.InternalWidth, 28), new Color(10, 10, 16, 220));
        UiPrimitives.StrokeRect(spriteBatch, _pixel, new Rectangle(0, 0, _game.InternalWidth, 28), new Color(255, 255, 255, 18));

        // Button
        UiPrimitives.FillRect(spriteBatch, _pixel, btn, hover ? new Color(70, 120, 255, 220) : new Color(36, 54, 90, 210));
        UiPrimitives.StrokeRect(spriteBatch, _pixel, btn, new Color(255, 255, 255, 50));

        // 状态指示点（右上角）
        var dot = new Rectangle(_game.InternalWidth - 12, 10, 6, 6);
        UiPrimitives.FillRect(spriteBatch, _pixel, dot, _paused ? new Color(255, 170, 80) : new Color(120, 255, 160));

        spriteBatch.End();
    }
}

