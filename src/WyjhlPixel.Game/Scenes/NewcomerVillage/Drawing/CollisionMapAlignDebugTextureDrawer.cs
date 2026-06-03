using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 在全屏对照模式下绘制底图与碰撞图（按视图模式分发）。
/// </summary>
public static class CollisionMapAlignDebugTextureDrawer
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
    CollisionMapAlignDebugViewDrawer.Draw(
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
