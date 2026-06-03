namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 深度绘制项排序比较（Y 升序，同 Y 时主角最后绘制）。
/// </summary>
public static class WorldDepthDrawEntryComparer
{
  /// <summary>
  /// 比较两项绘制顺序。
  /// </summary>
  /// <param name="a">左项。</param>
  /// <param name="b">右项。</param>
  /// <returns>比较结果。</returns>
  public static int Compare(WorldDepthDrawEntry a, WorldDepthDrawEntry b)
  {
    int byY = a.SortY.CompareTo(b.SortY);
    if (byY != 0)
      return byY;
    return CompareKindWhenSortYEqual(a.Kind, b.Kind);
  }

  private static int CompareKindWhenSortYEqual(
    WorldDepthDrawKind left,
    WorldDepthDrawKind right)
  {
    int orderA = WorldDepthDrawKindSortOrder.Get(left);
    int orderB = WorldDepthDrawKindSortOrder.Get(right);
    return orderA.CompareTo(orderB);
  }
}
