using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace WyjhlPixel.Core.Input;

public sealed class InputState
{
    private KeyboardState _kbPrev;
    private KeyboardState _kbCur;
    private MouseState _mousePrev;
    private MouseState _mouseCur;

    public void Update()
    {
        _kbPrev = _kbCur;
        _mousePrev = _mouseCur;
        _kbCur = Keyboard.GetState();
        _mouseCur = Mouse.GetState();
    }

    public bool IsKeyDown(Keys key) => _kbCur.IsKeyDown(key);
    public bool IsKeyPressed(Keys key) => _kbCur.IsKeyDown(key) && _kbPrev.IsKeyUp(key);

    public Point MousePosition => _mouseCur.Position;
    public bool LeftClicked => _mouseCur.LeftButton == ButtonState.Released && _mousePrev.LeftButton == ButtonState.Pressed;
    public bool LeftDown => _mouseCur.LeftButton == ButtonState.Pressed;
}

