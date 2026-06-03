using System;
using System.Collections.Generic;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 按世界 Y 排序建筑，保证前后遮挡正确。
/// </summary>
public static class BuildingDrawSorter
{
  /// <summary>
  /// 返回按绘制顺序排序后的建筑列表（Y 升序）。
  /// </summary>
  /// <param name="placements">原始摆放。</param>
  /// <returns>排序后的副本。</returns>
  public static BuildingPlacementEntry[] SortByDepth(
    IReadOnlyList<BuildingPlacementEntry> placements)
  {
    var copy = new BuildingPlacementEntry[placements.Count];
    for (int i = 0; i < placements.Count; i++)
      copy[i] = placements[i];
    Array.Sort(copy, static (a, b) => a.WorldPosition.Y.CompareTo(b.WorldPosition.Y));
    return copy;
  }
}
