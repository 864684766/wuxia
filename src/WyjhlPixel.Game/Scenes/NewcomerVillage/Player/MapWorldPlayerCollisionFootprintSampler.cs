using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Player;

/// <summary>
/// 生成带类别的主角碰撞采样点（脚底线 + 方向前探）。
/// </summary>
public static class MapWorldPlayerCollisionFootprintSampler
{
  /// <summary>
  /// 构建碰撞采样点。
  /// </summary>
  /// <param name="feetBottomCenter">精灵底边中心。</param>
  /// <param name="facing">面朝方向。</param>
  /// <param name="moveDir">本轴行进方向。</param>
  /// <returns>采样点列表。</returns>
  public static IReadOnlyList<MapWorldPlayerCollisionSamplePoint> Sample(
    Vector2 feetBottomCenter,
    PlayerFacing facing,
    PlayerMoveCollisionDirection moveDir)
  {
    var list = new List<MapWorldPlayerCollisionSamplePoint>(5);
    MapWorldPlayerCollisionFootLineTaggedAppender.Append(list, feetBottomCenter);
    MapWorldPlayerCollisionDirectionalLeadAppender.Append(
      list, feetBottomCenter, facing, moveDir);
    return list;
  }
}
