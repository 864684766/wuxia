using System.Collections.Generic;
using Microsoft.Xna.Framework;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation.Analysis;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Player;

/// <summary>
/// 判定主角是否不可行走（分级膨胀：脚底加距、窄道前探放宽）。
/// </summary>
public static class MapWorldBlockedChecker
{
  /// <summary>
  /// 判定主角当前位置是否阻挡。
  /// </summary>
  /// <param name="collisionState">行走碰撞状态。</param>
  /// <param name="playerState">主角状态。</param>
  /// <returns>是否阻挡。</returns>
  public static bool IsBlocked(
    MapWalkabilityCollisionState collisionState,
    NewcomerVillagePlayerState playerState)
  {
    return IsBlockedAt(
      collisionState,
      playerState.Position,
      playerState.Facing,
      PlayerMoveCollisionDirection.None);
  }

  /// <summary>
  /// 判定指定位置在指定行进方向下是否阻挡。
  /// </summary>
  /// <param name="collisionState">行走碰撞状态。</param>
  /// <param name="feetBottomCenter">底边中心。</param>
  /// <param name="facing">面朝方向。</param>
  /// <param name="moveDir">本轴行进方向。</param>
  /// <returns>是否阻挡。</returns>
  public static bool IsBlockedAt(
    MapWalkabilityCollisionState collisionState,
    Vector2 feetBottomCenter,
    PlayerFacing facing,
    PlayerMoveCollisionDirection moveDir)
  {
    var samples = MapWorldPlayerCollisionFootprintSampler.Sample(
      feetBottomCenter, facing, moveDir);
    return IsAnySampleBlocked(
      collisionState, feetBottomCenter, moveDir, samples);
  }

  private static bool IsAnySampleBlocked(
    MapWalkabilityCollisionState collisionState,
    Vector2 feetBottomCenter,
    PlayerMoveCollisionDirection moveDir,
    IReadOnlyList<MapWorldPlayerCollisionSamplePoint> samples)
  {
    var buffer = collisionState.Collision;
    foreach (var sample in samples)
    {
      int inflate = MapCollisionPlayerInflateRadiusResolver.Resolve(
        buffer, feetBottomCenter, moveDir, sample.Kind);
      if (MapWalkabilityWorldPointBlockedChecker.IsBlockedAtInflate(
            collisionState, sample.Position.X, sample.Position.Y, inflate))
        return true;
    }
    return false;
  }
}
