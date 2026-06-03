using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Core.Camera;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 构建全屏对照模式下底图/碰撞图的目标矩形。
/// </summary>
public static class CollisionMapAlignDebugBaseDestBuilder
{
  /// <summary>
  /// 底图矩形（世界原点锚定）。
  /// </summary>
  /// <param name="baseMap">村落地图。</param>
  /// <param name="cameraPosition">相机焦点。</param>
  /// <param name="zoom">缩放。</param>
  /// <param name="viewportWidth">视口宽。</param>
  /// <param name="viewportHeight">视口高。</param>
  /// <returns>屏幕矩形。</returns>
  public static Rectangle BuildBase(
    Texture2D baseMap,
    Vector2 cameraPosition,
    float zoom,
    int viewportWidth,
    int viewportHeight)
  {
    var frame = CameraFrameScreenStateBuilder.Build(
      cameraPosition, zoom, viewportWidth, viewportHeight);
    return CollisionMapAlignDebugDestRectBuilder.Build(
      baseMap.Width, baseMap.Height, Vector2.Zero, frame, zoom);
  }

  /// <summary>
  /// 碰撞图矩形（含校准偏移）。
  /// </summary>
  /// <param name="baseMap">村落地图（尺寸基准）。</param>
  /// <param name="cameraPosition">相机焦点。</param>
  /// <param name="zoom">缩放。</param>
  /// <param name="viewportWidth">视口宽。</param>
  /// <param name="viewportHeight">视口高。</param>
  /// <returns>屏幕矩形。</returns>
  public static Rectangle BuildCollision(
    Texture2D baseMap,
    Vector2 cameraPosition,
    float zoom,
    int viewportWidth,
    int viewportHeight)
  {
    var frame = CameraFrameScreenStateBuilder.Build(
      cameraPosition, zoom, viewportWidth, viewportHeight);
    var offset = CollisionMapAlignDebugWorldOffsetReader.Read();
    return CollisionMapAlignDebugDestRectBuilder.Build(
      baseMap.Width, baseMap.Height, offset, frame, zoom);
  }
}
