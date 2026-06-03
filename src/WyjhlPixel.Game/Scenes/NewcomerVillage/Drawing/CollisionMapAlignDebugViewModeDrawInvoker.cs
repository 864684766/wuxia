using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 按枚举调用对应的全屏对照绘制器。
/// </summary>
public static class CollisionMapAlignDebugViewModeDrawInvoker
{
  /// <summary>
  /// 执行当前模式的绘制。
  /// </summary>
  /// <param name="spriteBatch">批绘制器。</param>
  /// <param name="baseMap">村落地图。</param>
  /// <param name="collisionMap">碰撞底图。</param>
  /// <param name="cameraPosition">相机焦点。</param>
  /// <param name="zoom">缩放。</param>
  /// <param name="viewportWidth">视口宽。</param>
  /// <param name="viewportHeight">视口高。</param>
  /// <param name="viewMode">显示方式。</param>
  public static void Invoke(
    SpriteBatch spriteBatch,
    Texture2D baseMap,
    Texture2D collisionMap,
    Vector2 cameraPosition,
    float zoom,
    int viewportWidth,
    int viewportHeight,
    CollisionMapAlignDebugViewMode viewMode)
  {
    if (viewMode == CollisionMapAlignDebugViewMode.BaseOnly)
      InvokeBaseOnly(spriteBatch, baseMap, cameraPosition, zoom, viewportWidth, viewportHeight);
    else if (viewMode == CollisionMapAlignDebugViewMode.CollisionOnly)
      InvokeCollisionOnly(spriteBatch, baseMap, collisionMap, cameraPosition, zoom, viewportWidth, viewportHeight);
    else
      InvokeOverlay(spriteBatch, baseMap, collisionMap, cameraPosition, zoom, viewportWidth, viewportHeight);
  }

  private static void InvokeBaseOnly(
    SpriteBatch spriteBatch,
    Texture2D baseMap,
    Vector2 cameraPosition,
    float zoom,
    int viewportWidth,
    int viewportHeight)
  {
    CollisionMapAlignDebugBaseOnlyViewDrawer.Draw(
      spriteBatch, baseMap, cameraPosition, zoom, viewportWidth, viewportHeight);
  }

  private static void InvokeCollisionOnly(
    SpriteBatch spriteBatch,
    Texture2D baseMap,
    Texture2D collisionMap,
    Vector2 cameraPosition,
    float zoom,
    int viewportWidth,
    int viewportHeight)
  {
    CollisionMapAlignDebugCollisionOnlyViewDrawer.Draw(
      spriteBatch, baseMap, collisionMap, cameraPosition, zoom, viewportWidth, viewportHeight);
  }

  private static void InvokeOverlay(
    SpriteBatch spriteBatch,
    Texture2D baseMap,
    Texture2D collisionMap,
    Vector2 cameraPosition,
    float zoom,
    int viewportWidth,
    int viewportHeight)
  {
    CollisionMapAlignDebugOverlayViewDrawer.Draw(
      spriteBatch, baseMap, collisionMap, cameraPosition, zoom, viewportWidth, viewportHeight);
  }
}
