using Microsoft.Xna.Framework;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Physics;

/// <summary>
/// 将行走边界线段转为带法线的障碍线段。
/// </summary>
public static class WalkabilityBoundaryToObstacleSegmentConverter
{
  /// <summary>
  /// 转换单条边界线段。
  /// </summary>
  /// <param name="source">源线段。</param>
  /// <returns>障碍线段。</returns>
  public static ObstacleSegment Convert(WalkabilityBoundarySegment source)
  {
    var normal = ResolveNormal(source);
    return new ObstacleSegment(source.Start, source.End, normal);
  }

  private static Vector2 ResolveNormal(WalkabilityBoundarySegment source)
  {
    bool horizontal = source.Start.Y == source.End.Y;
    if (horizontal)
      return ResolveHorizontalNormal(source.IsWalkableSide);
    return ResolveVerticalNormal(source.IsWalkableSide);
  }

  private static Vector2 ResolveHorizontalNormal(bool walkableAbove)
  {
    return walkableAbove ? new Vector2(0f, -1f) : new Vector2(0f, 1f);
  }

  private static Vector2 ResolveVerticalNormal(bool walkableLeft)
  {
    return walkableLeft ? new Vector2(-1f, 0f) : new Vector2(1f, 0f);
  }
}
