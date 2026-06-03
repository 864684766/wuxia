using Microsoft.Xna.Framework;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Player;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 根据可走跨度判断当前是否处于窄道/桥梁区域。
/// </summary>
public static class MapCollisionNarrowCorridorDetector
{
  /// <summary>
  /// 是否为窄道（前探点可放宽膨胀，避免空气墙）。
  /// </summary>
  /// <param name="buffer">碰撞缓存。</param>
  /// <param name="feetBottomCenter">脚底中心。</param>
  /// <param name="moveDir">行进方向。</param>
  /// <returns>是否窄道。</returns>
  public static bool IsNarrow(
    MapCollisionPixelBuffer buffer,
    Vector2 feetBottomCenter,
    PlayerMoveCollisionDirection moveDir)
  {
    if (moveDir == PlayerMoveCollisionDirection.None)
      return false;
    float span = MeasureSpan(buffer, feetBottomCenter, moveDir);
    return span <= MapCollisionMaskConfig.NarrowCorridorMaxSpanPixels;
  }

  private static float MeasureSpan(
    MapCollisionPixelBuffer buffer,
    Vector2 feet,
    PlayerMoveCollisionDirection moveDir)
  {
    float footY = feet.Y;
    if (IsHorizontalMove(moveDir))
    {
      return MapCollisionHorizontalWalkableSpanMeasurer.Measure(
        buffer, footY, feet.X);
    }
    return MapCollisionVerticalWalkableSpanMeasurer.Measure(
      buffer, feet.X, footY);
  }

  private static bool IsHorizontalMove(PlayerMoveCollisionDirection moveDir)
  {
    return moveDir == PlayerMoveCollisionDirection.Left
      || moveDir == PlayerMoveCollisionDirection.Right;
  }
}
