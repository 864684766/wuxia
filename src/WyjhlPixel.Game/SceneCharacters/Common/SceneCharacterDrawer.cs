using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

namespace WyjhlPixel.Game.SceneCharacters.Common;

/// <summary>
/// 按世界底边中心绘制场景人物精灵。
/// </summary>
public static class SceneCharacterDrawer
{
  /// <summary>
  /// 绘制一名场景人物。
  /// </summary>
  /// <param name="spriteBatch">批绘制器。</param>
  /// <param name="texture">人物纹理。</param>
  /// <param name="sourceRect">当前帧源矩形。</param>
  /// <param name="worldBottomCenter">世界底边中心。</param>
  /// <param name="worldScale">世界缩放。</param>
  /// <param name="layerDepth">层深度。</param>
  public static void Draw(
    SpriteBatch spriteBatch,
    Texture2D texture,
    Rectangle sourceRect,
    Vector2 worldBottomCenter,
    float worldScale,
    float layerDepth)
  {
    SpriteDrawHelper.DrawBottomCenter(
      spriteBatch,
      texture,
      sourceRect,
      worldBottomCenter,
      worldScale,
      layerDepth);
  }
}
