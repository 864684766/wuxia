using WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Physics;

/// <summary>
/// 批量转换边界线段为障碍线段数组。
/// </summary>
public static class ObstacleSegmentArrayBuilder
{
  /// <summary>
  /// 构建障碍线段数组。
  /// </summary>
  /// <param name="sources">源边界线段。</param>
  /// <returns>障碍线段数组。</returns>
  public static ObstacleSegment[] Build(
    WalkabilityBoundarySegment[] sources)
  {
    var output = new ObstacleSegment[sources.Length];
    for (int i = 0; i < sources.Length; i++)
      output[i] = WalkabilityBoundaryToObstacleSegmentConverter.Convert(sources[i]);
    return output;
  }
}
