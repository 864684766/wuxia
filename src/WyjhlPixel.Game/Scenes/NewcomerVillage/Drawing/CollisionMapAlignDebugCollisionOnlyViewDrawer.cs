using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 对照模式：仅绘制碰撞 PNG（黑底白路）。
/// </summary>
public static class CollisionMapAlignDebugCollisionOnlyViewDrawer
{
  /// <summary>
  /// 绘制仅碰撞图视图。
  /// </summary>
  /// <param name="spriteBatch">批绘制器。</param>
  /// <param name="baseMap">村落地图（尺寸基准）。</param>
  /// <param name="collisionMap">碰撞底图。</param>
  /// <param name="cameraPosition">相机焦点。</param>
  /// <param name="zoom">缩放。</param>
  /// <param name="viewportWidth">视口宽。</param>
  /// <param name="viewportHeight">视口高。</param>
  public static void Draw(
    SpriteBatch spriteBatch,
    Texture2D baseMap,
    Texture2D collisionMap,
    Vector2 cameraPosition,
    float zoom,
    int viewportWidth,
    int viewportHeight)
  {
    var dest = CollisionMapAlignDebugBaseDestBuilder.BuildCollision(
      baseMap, cameraPosition, zoom, viewportWidth, viewportHeight);
    spriteBatch.Draw(collisionMap, dest, Color.White);
  }
}
