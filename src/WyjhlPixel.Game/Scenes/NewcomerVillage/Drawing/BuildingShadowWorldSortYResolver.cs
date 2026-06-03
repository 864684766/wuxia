using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 阴影深度排序 Y：与建筑脚底一致，靠 Kind 先于建筑绘制。
/// </summary>
public static class BuildingShadowWorldSortYResolver
{
  /// <summary>同 Y 时阴影先于建筑的排序微调。</summary>
  public const float SortYEpsilon = 0.001f;

  /// <summary>
  /// 解析阴影排序 Y（略小于脚底，稳定排在建筑前）。
  /// </summary>
  /// <param name="placement">建筑摆放。</param>
  /// <returns>排序 Y。</returns>
  public static float Resolve(BuildingPlacementEntry placement)
  {
    return placement.WorldPosition.Y - SortYEpsilon;
  }
}
