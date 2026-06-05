namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 同 Y 时深度队列内的绘制先后顺序（数值越小越先画）。
/// </summary>
public static class WorldDepthDrawKindSortOrder
{
  /// <summary>
  /// 获取类型的排序权重。
  /// </summary>
  /// <param name="kind">绘制类型。</param>
  /// <returns>排序权重。</returns>
  public static int Get(WorldDepthDrawKind kind)
  {
    if (kind == WorldDepthDrawKind.BuildingShadow)
      return 0;
    if (kind == WorldDepthDrawKind.Building)
      return 1;
    if (kind == WorldDepthDrawKind.Chest)
      return 2;
    if (kind == WorldDepthDrawKind.SceneCharacter)
      return 3;
    if (kind == WorldDepthDrawKind.WalkingNpc)
      return 4;
    return 5;
  }
}
