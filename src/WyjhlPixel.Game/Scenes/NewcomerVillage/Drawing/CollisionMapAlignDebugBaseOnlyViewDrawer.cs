using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 对照模式：仅绘制村落地图。
/// </summary>
public static class CollisionMapAlignDebugBaseOnlyViewDrawer
{
  /// <summary>
  /// 绘制仅底图视图。
  /// </summary>
  /// <param name="spriteBatch">批绘制器。</param>
  /// <param name="baseMap">村落地图。</param>
  /// <param name="cameraPosition">相机焦点。</param>
  /// <param name="zoom">缩放。</param>
  /// <param name="viewportWidth">视口宽。</param>
  /// <param name="viewportHeight">视口高。</param>
  public static void Draw(
    SpriteBatch spriteBatch,
    Texture2D baseMap,
    Vector2 cameraPosition,
    float zoom,
    int viewportWidth,
    int viewportHeight)
  {
    var dest = CollisionMapAlignDebugBaseDestBuilder.BuildBase(
      baseMap, cameraPosition, zoom, viewportWidth, viewportHeight);
    spriteBatch.Draw(baseMap, dest, Color.White);
  }
}
