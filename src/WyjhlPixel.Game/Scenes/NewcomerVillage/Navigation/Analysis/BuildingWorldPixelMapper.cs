using Microsoft.Xna.Framework;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 建筑精灵局部像素映射到世界坐标。
/// </summary>
public static class BuildingWorldPixelMapper
{
  /// <summary>
  /// 将源矩形内局部像素映射为世界坐标。
  /// </summary>
  /// <param name="localX">源内 X。</param>
  /// <param name="localY">源内 Y。</param>
  /// <param name="source">源矩形。</param>
  /// <param name="worldBottomCenter">世界底边中心。</param>
  /// <param name="worldScale">世界缩放。</param>
  /// <returns>世界坐标。</returns>
  public static Vector2 ToWorld(
    int localX,
    int localY,
    Rectangle source,
    Vector2 worldBottomCenter,
    float worldScale)
  {
    float scaledW = source.Width * worldScale;
    float scaledH = source.Height * worldScale;
    float left = worldBottomCenter.X - scaledW * 0.5f;
    float top = worldBottomCenter.Y - scaledH;
    float wx = left + localX * worldScale;
    float wy = top + localY * worldScale;
    return new Vector2(wx, wy);
  }

  /// <summary>
  /// 建筑绘制使用的世界缩放。</summary>
  public static float BuildingWorldScale =>
    NewcomerVillageBuildingScaleConfig.WorldScale;
}
