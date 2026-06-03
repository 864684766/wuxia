using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

namespace WyjhlPixel.Game.SceneCharacters.Common;

/// <summary>
/// 躯体中心锚点 + 位置补偿，脚底仍落在指定世界坐标。
/// </summary>
public static class SceneCharacterCenterStableFootPinnedDrawer
{
  /// <summary>
  /// 绘制一帧。
  /// </summary>
  /// <param name="spriteBatch">批绘制器。</param>
  /// <param name="texture">纹理。</param>
  /// <param name="sourceRect">源矩形。</param>
  /// <param name="origin">绘制原点（列内像素）。</param>
  /// <param name="drawPosition">世界绘制位置。</param>
  /// <param name="worldScale">世界缩放。</param>
  /// <param name="cameraZoom">相机缩放。</param>
  /// <param name="layerDepth">层深度。</param>
  public static void Draw(
    SpriteBatch spriteBatch,
    Texture2D texture,
    Rectangle sourceRect,
    SceneCharacterSpriteFramePivot origin,
    Vector2 drawPosition,
    float worldScale,
    float cameraZoom,
    float layerDepth)
  {
    var originVec = new Vector2(origin.OriginX, origin.OriginY);
    SpriteDrawHelperFootPinnedDraw.Draw(
      spriteBatch,
      texture,
      sourceRect,
      originVec,
      drawPosition,
      worldScale,
      cameraZoom,
      layerDepth);
  }
}
