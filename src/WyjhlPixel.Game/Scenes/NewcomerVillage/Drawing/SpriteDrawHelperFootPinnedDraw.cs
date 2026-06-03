using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Core.Camera;
using WyjhlPixel.Game.SceneCharacters.Common;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 脚底锚点绘制（position=脚点，origin=帧内脚点）。
/// </summary>
public static class SpriteDrawHelperFootPinnedDraw
{
  /// <summary>
  /// 绘制精灵。
  /// </summary>
  /// <param name="spriteBatch">批绘制器。</param>
  /// <param name="texture">纹理。</param>
  /// <param name="sourceRect">源矩形。</param>
  /// <param name="originInSource">源内锚点。</param>
  /// <param name="worldFeet">世界脚底。</param>
  /// <param name="worldScale">统一缩放。</param>
  /// <param name="cameraZoom">相机缩放。</param>
  /// <param name="layerDepth">层深度。</param>
  public static void Draw(
    SpriteBatch spriteBatch,
    Texture2D texture,
    Rectangle sourceRect,
    Vector2 originInSource,
    Vector2 worldFeet,
    float worldScale,
    float cameraZoom,
    float layerDepth)
  {
    var feet = CameraPositionSnapper.Snap(worldFeet, cameraZoom);
    float drawScale = SceneCharacterFootPinnedDrawScaleSnapper.Snap(
      worldScale, cameraZoom);
    spriteBatch.Draw(
      texture,
      feet,
      sourceRect,
      Color.White,
      0f,
      originInSource,
      drawScale,
      SpriteEffects.None,
      layerDepth);
  }
}
