using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 宝箱精灵局部像素映射到世界坐标。
/// </summary>
public static class TreasureChestWorldPixelMapper
{
  /// <summary>
  /// 将源矩形内局部像素映射为世界坐标（底部中心锚点）。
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
    return BuildingWorldPixelMapper.ToWorld(
      localX, localY, source, worldBottomCenter, worldScale);
  }
}
