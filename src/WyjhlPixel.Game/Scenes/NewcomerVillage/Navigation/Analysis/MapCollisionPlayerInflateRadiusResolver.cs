using Microsoft.Xna.Framework;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Player;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

/// <summary>
/// 为主角碰撞采样点解析障碍膨胀半径（岸边加距、窄道减膨胀）。
/// </summary>
public static class MapCollisionPlayerInflateRadiusResolver
{
  /// <summary>
  /// 解析采样点应用的膨胀像素数。
  /// </summary>
  /// <param name="buffer">碰撞缓存。</param>
  /// <param name="feetBottomCenter">脚底中心。</param>
  /// <param name="moveDir">行进方向。</param>
  /// <param name="kind">采样类别。</param>
  /// <returns>膨胀半径。</returns>
  public static int Resolve(
    MapCollisionPixelBuffer buffer,
    Vector2 feetBottomCenter,
    PlayerMoveCollisionDirection moveDir,
    PlayerCollisionSampleKind kind)
  {
    bool narrow = MapCollisionNarrowCorridorDetector.IsNarrow(
      buffer, feetBottomCenter, moveDir);
    if (kind == PlayerCollisionSampleKind.FootLine)
      return ResolveFootInflate(narrow);
    return ResolveLeadInflate(narrow);
  }

  private static int ResolveFootInflate(bool narrow)
  {
    if (narrow)
      return MapCollisionMaskConfig.NarrowPathFootObstacleInflatePixels;
    return MapCollisionMaskConfig.PlayerSafetyObstacleInflatePixels;
  }

  private static int ResolveLeadInflate(bool narrow)
  {
    if (narrow)
      return MapCollisionMaskConfig.NarrowPathLeadObstacleInflatePixels;
    return MapCollisionMaskConfig.PlayerSafetyObstacleInflatePixels;
  }
}
