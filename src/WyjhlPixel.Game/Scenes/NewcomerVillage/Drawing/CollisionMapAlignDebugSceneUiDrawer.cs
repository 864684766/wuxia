using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 碰撞全屏对照模式下的屏幕 UI 入口。
/// </summary>
public static class CollisionMapAlignDebugSceneUiDrawer
{
  /// <summary>
  /// 按配置绘制对照 HUD（默认关闭装饰）。
  /// </summary>
  /// <param name="spriteBatch">批绘制器。</param>
  /// <param name="pixel">1×1 贴图。</param>
  /// <param name="viewportWidth">视口宽。</param>
  /// <param name="viewportHeight">视口高。</param>
  /// <param name="baseMap">村落地图。</param>
  /// <param name="collisionMap">碰撞底图。</param>
  /// <param name="viewMode">当前视图。</param>
  public static void Draw(
    SpriteBatch spriteBatch,
    Texture2D pixel,
    int viewportWidth,
    int viewportHeight,
    Texture2D baseMap,
    Texture2D collisionMap,
    CollisionMapAlignDebugViewMode viewMode)
  {
    CollisionMapAlignDebugChromeDrawer.DrawIfEnabled(
      spriteBatch,
      pixel,
      viewportWidth,
      viewportHeight,
      baseMap,
      collisionMap,
      viewMode);
  }
}
