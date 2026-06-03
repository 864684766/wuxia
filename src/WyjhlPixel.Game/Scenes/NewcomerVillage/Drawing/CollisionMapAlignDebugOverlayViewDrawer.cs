using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 对照模式：底图 + 半透明碰撞 PNG。
/// </summary>
public static class CollisionMapAlignDebugOverlayViewDrawer
{
  /// <summary>
  /// 绘制叠放视图。
  /// </summary>
  /// <param name="spriteBatch">批绘制器。</param>
  /// <param name="baseMap">村落地图。</param>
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
    DrawBase(spriteBatch, baseMap, cameraPosition, zoom, viewportWidth, viewportHeight);
    DrawCollision(spriteBatch, baseMap, collisionMap, cameraPosition, zoom, viewportWidth, viewportHeight);
  }

  private static void DrawBase(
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

  private static void DrawCollision(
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
    spriteBatch.Draw(
      collisionMap,
      dest,
      NewcomerVillageCollisionAlignDebugConfig.CollisionOverlayTint);
  }
}
