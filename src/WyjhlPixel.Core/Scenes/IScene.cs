using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace WyjhlPixel.Core.Scenes;

public interface IScene
{
    void OnEnter();
    void OnExit();

    void Update(GameTime gameTime);

    /// <summary>世界层（跟随相机/世界坐标）。</summary>
    void DrawWorld(GameTime gameTime, SpriteBatch spriteBatch);

    /// <summary>UI 层（屏幕坐标）。</summary>
    void DrawUi(GameTime gameTime, SpriteBatch spriteBatch);
}

