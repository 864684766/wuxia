using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 全屏对照模式世界层绘制入口。
/// </summary>
public static class CollisionMapAlignDebugViewDrawer
{
  /// <summary>
  /// 绘制当前对照视图。
  /// </summary>
  /// <param name="spriteBatch">批绘制器。</param>
  /// <param name="baseMap">村落地图。</param>
  /// <param name="collisionMap">碰撞底图。</param>
  /// <param name="cameraPosition">相机焦点。</param>
  /// <param name="zoom">缩放。</param>
  /// <param name="viewportWidth">视口宽。</param>
  /// <param name="viewportHeight">视口高。</param>
  /// <param name="viewMode">显示方式。</param>
  public static void Draw(
    SpriteBatch spriteBatch,
    Texture2D baseMap,
    Texture2D collisionMap,
    Vector2 cameraPosition,
    float zoom,
    int viewportWidth,
    int viewportHeight,
    CollisionMapAlignDebugViewMode viewMode)
  {
    CollisionMapAlignDebugViewModeDrawInvoker.Invoke(
      spriteBatch,
      baseMap,
      collisionMap,
      cameraPosition,
      zoom,
      viewportWidth,
      viewportHeight,
      viewMode);
  }
}
