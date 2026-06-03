using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

namespace WyjhlPixel.Game.SceneCharacters.Common;

/// <summary>
/// 脚底锚点绘制（带 Alpha）。
/// </summary>
public static class SceneCharacterFootPinnedAlphaDrawer
{
  /// <summary>
  /// 绘制一帧。
  /// </summary>
  /// <param name="spriteBatch">批绘制器。</param>
  /// <param name="texture">纹理。</param>
  /// <param name="sourceRect">源矩形。</param>
  /// <param name="pivot">锚点。</param>
  /// <param name="worldFeet">脚底。</param>
  /// <param name="worldScale">缩放。</param>
  /// <param name="cameraZoom">相机缩放。</param>
  /// <param name="alpha">Alpha。</param>
  /// <param name="layerDepth">层深度。</param>
  public static void Draw(
    SpriteBatch spriteBatch,
    Texture2D texture,
    Rectangle sourceRect,
    SceneCharacterSpriteFramePivot pivot,
    Vector2 worldFeet,
    float worldScale,
    float cameraZoom,
    byte alpha,
    float layerDepth)
  {
    var origin = new Vector2(pivot.OriginX, pivot.OriginY);
    SpriteDrawHelperFootPinnedAlphaDraw.Draw(
      spriteBatch,
      texture,
      sourceRect,
      origin,
      worldFeet,
      worldScale,
      cameraZoom,
      alpha,
      layerDepth);
  }
}
