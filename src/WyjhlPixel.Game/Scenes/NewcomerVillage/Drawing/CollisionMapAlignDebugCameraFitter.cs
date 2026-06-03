using Microsoft.Xna.Framework;
using WyjhlPixel.Core.Camera;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 对照模式相机：居中并按配置 contain/cover 缩放。
/// </summary>
public static class CollisionMapAlignDebugCameraFitter
{
  /// <summary>
  /// 将相机设为地图中心并缩放至整图可见。
  /// </summary>
  /// <param name="camera">场景相机。</param>
  /// <param name="viewportWidth">逻辑视口宽。</param>
  /// <param name="viewportHeight">逻辑视口高。</param>
  /// <param name="mapWidth">底图宽。</param>
  /// <param name="mapHeight">底图高。</param>
  public static void ApplyFit(
    Camera2D camera,
    int viewportWidth,
    int viewportHeight,
    int mapWidth,
    int mapHeight)
  {
    camera.Position = ComputeCenter(mapWidth, mapHeight);
    camera.Zoom = CollisionMapAlignDebugZoomResolver.Resolve(
      viewportWidth, viewportHeight, mapWidth, mapHeight);
    camera.Position = CameraPositionSnapper.Snap(camera.Position, camera.Zoom);
  }

  private static Vector2 ComputeCenter(int mapWidth, int mapHeight)
  {
    return new Vector2(mapWidth * 0.5f, mapHeight * 0.5f);
  }
}
