using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 对照模式可选装饰 UI（HUD、边框、模式条）。
/// </summary>
public static class CollisionMapAlignDebugChromeDrawer
{
  /// <summary>
  /// 配置允许时绘制对照装饰。
  /// </summary>
  /// <param name="spriteBatch">批绘制器。</param>
  /// <param name="pixel">1×1 贴图。</param>
  /// <param name="viewportWidth">视口宽。</param>
  /// <param name="viewportHeight">视口高。</param>
  /// <param name="baseMap">村落地图。</param>
  /// <param name="collisionMap">碰撞底图。</param>
  /// <param name="viewMode">当前视图。</param>
  public static void DrawIfEnabled(
    SpriteBatch spriteBatch,
    Texture2D pixel,
    int viewportWidth,
    int viewportHeight,
    Texture2D baseMap,
    Texture2D collisionMap,
    CollisionMapAlignDebugViewMode viewMode)
  {
    if (!NewcomerVillageCollisionAlignDebugConfig.ShowAlignChrome)
      return;
    DrawChrome(
      spriteBatch,
      pixel,
      viewportWidth,
      viewportHeight,
      baseMap,
      collisionMap,
      viewMode);
  }

  private static void DrawChrome(
    SpriteBatch spriteBatch,
    Texture2D pixel,
    int viewportWidth,
    int viewportHeight,
    Texture2D baseMap,
    Texture2D collisionMap,
    CollisionMapAlignDebugViewMode viewMode)
  {
    CollisionMapAlignDebugHudDrawer.Draw(
      spriteBatch,
      pixel,
      viewportWidth,
      baseMap.Width,
      baseMap.Height,
      collisionMap.Width,
      collisionMap.Height);
    CollisionMapAlignDebugHudHintDrawer.Draw(spriteBatch, pixel, viewportWidth);
    CollisionMapAlignDebugFrameDrawer.Draw(spriteBatch, pixel, viewportWidth, viewportHeight);
    CollisionMapAlignDebugModeBannerDrawer.Draw(
      spriteBatch, pixel, viewportWidth, viewportHeight, viewMode);
  }
}
