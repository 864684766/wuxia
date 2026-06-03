namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

/// <summary>
/// 按顺序拼接多段建筑摆放数组。
/// </summary>
public static class NewcomerVillageBuildingPlacementSegmentMerger
{
  /// <summary>
  /// 合并多段摆放条目为单一数组。
  /// </summary>
  /// <param name="segments">各分区摆放数组。</param>
  /// <returns>合并后的全部条目。</returns>
  public static BuildingPlacementEntry[] Merge(
    params BuildingPlacementEntry[][] segments)
  {
    int total = CountTotal(segments);
    var merged = new BuildingPlacementEntry[total];
    CopySegments(merged, segments);
    return merged;
  }

  private static int CountTotal(BuildingPlacementEntry[][] segments)
  {
    int total = 0;
    for (int i = 0; i < segments.Length; i++)
      total += segments[i].Length;
    return total;
  }

  private static void CopySegments(
    BuildingPlacementEntry[] target,
    BuildingPlacementEntry[][] segments)
  {
    int offset = 0;
    for (int i = 0; i < segments.Length; i++)
    {
      CopyOneSegment(target, offset, segments[i]);
      offset += segments[i].Length;
    }
  }

  private static void CopyOneSegment(
    BuildingPlacementEntry[] target,
    int offset,
    BuildingPlacementEntry[] source)
  {
    for (int i = 0; i < source.Length; i++)
      target[offset + i] = source[i];
  }
}
