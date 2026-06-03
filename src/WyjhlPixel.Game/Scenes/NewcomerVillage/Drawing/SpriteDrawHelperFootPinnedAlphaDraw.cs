using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Core.Camera;
using WyjhlPixel.Game.SceneCharacters.Common;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 脚底锚点绘制（支持 Alpha 叠化）。
/// </summary>
public static class SpriteDrawHelperFootPinnedAlphaDraw
{
  /// <summary>
  /// 绘制带透明度的精灵。
  /// </summary>
  /// <param name="spriteBatch">批绘制器。</param>
  /// <param name="texture">纹理。</param>
  /// <param name="sourceRect">源矩形。</param>
  /// <param name="originInSource">源内锚点。</param>
  /// <param name="worldFeet">世界脚底。</param>
  /// <param name="worldScale">缩放。</param>
  /// <param name="cameraZoom">相机缩放。</param>
  /// <param name="alpha">Alpha [0,255]。</param>
  /// <param name="layerDepth">层深度。</param>
  public static void Draw(
    SpriteBatch spriteBatch,
    Texture2D texture,
    Rectangle sourceRect,
    Vector2 originInSource,
    Vector2 worldFeet,
    float worldScale,
    float cameraZoom,
    byte alpha,
    float layerDepth)
  {
    var feet = CameraPositionSnapper.Snap(worldFeet, cameraZoom);
    float drawScale = SceneCharacterFootPinnedDrawScaleSnapper.Snap(
      worldScale, cameraZoom);
    var color = new Color((byte)255, (byte)255, (byte)255, alpha);
    spriteBatch.Draw(
      texture,
      feet,
      sourceRect,
      color,
      0f,
      originInSource,
      drawScale,
      SpriteEffects.None,
      layerDepth);
  }
}
