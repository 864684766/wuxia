using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 判断世界点是否落入强制可走地形补丁。
/// </summary>
public static class MapForcedWalkablePatchChecker
{
  /// <summary>
  /// 世界点是否强制可走。
  /// </summary>
  /// <param name="worldX">世界 X。</param>
  /// <param name="worldY">世界 Y。</param>
  /// <returns>是否强制可走。</returns>
  public static bool IsForcedWalkable(float worldX, float worldY)
  {
    foreach (var patch in MapForcedWalkablePatchConfig.Patches)
    {
      if (IsInside(patch, worldX, worldY))
        return true;
    }
    return false;
  }

  private static bool IsInside(
    MapForcedWalkablePatchRect patch,
    float worldX,
    float worldY)
  {
    return worldX >= patch.MinX && worldX <= patch.MaxX
      && worldY >= patch.MinY && worldY <= patch.MaxY;
  }
}
