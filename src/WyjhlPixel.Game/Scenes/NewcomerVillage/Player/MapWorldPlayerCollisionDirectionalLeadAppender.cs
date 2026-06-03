using System.Collections.Generic;
using Microsoft.Xna.Framework;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Player;

/// <summary>
/// 追加行进方向前探采样点（窄道处使用更小膨胀）。
/// </summary>
public static class MapWorldPlayerCollisionDirectionalLeadAppender
{
  /// <summary>
  /// 按行进方向追加前探点。
  /// </summary>
  /// <param name="list">目标列表。</param>
  /// <param name="feetBottomCenter">精灵底边中心。</param>
  /// <param name="facing">面朝方向。</param>
  /// <param name="moveDir">行进方向。</param>
  public static void Append(
    List<MapWorldPlayerCollisionSamplePoint> list,
    Vector2 feetBottomCenter,
    PlayerFacing facing,
    PlayerMoveCollisionDirection moveDir)
  {
    switch (moveDir)
    {
      case PlayerMoveCollisionDirection.Right:
        AppendLeadX(list, feetBottomCenter, NewcomerVillagePlayerCollisionConfig.ForwardLead);
        return;
      case PlayerMoveCollisionDirection.Left:
        AppendLeadX(list, feetBottomCenter, -NewcomerVillagePlayerCollisionConfig.ForwardLead);
        return;
      case PlayerMoveCollisionDirection.Down:
        AppendLeadY(list, feetBottomCenter, NewcomerVillagePlayerCollisionConfig.DownwardFootLead);
        return;
      case PlayerMoveCollisionDirection.Up:
        AppendUpLead(list, feetBottomCenter, facing);
        return;
    }
  }

  private static void AppendLeadX(
    List<MapWorldPlayerCollisionSamplePoint> list,
    Vector2 feet,
    float dx)
  {
    float y = MapWorldPlayerCollisionFootYResolver.Resolve(feet.Y);
    AddLead(list, feet.X + dx, y);
  }

  private static void AppendLeadY(
    List<MapWorldPlayerCollisionSamplePoint> list,
    Vector2 feet,
    float dy)
  {
    AddLead(list, feet.X, feet.Y + dy);
  }

  private static void AppendUpLead(
    List<MapWorldPlayerCollisionSamplePoint> list,
    Vector2 feet,
    PlayerFacing facing)
  {
    float h = UserRoleCollisionDisplayHeightCalculator.GetIdleWorldHeight(facing);
    float ratio = NewcomerVillagePlayerCollisionConfig.UpwardBodyLeadRatio;
    float bodyY = feet.Y - h * ratio;
    AddLead(list, feet.X, bodyY);
  }

  private static void AddLead(
    List<MapWorldPlayerCollisionSamplePoint> list,
    float x,
    float y)
  {
    list.Add(new MapWorldPlayerCollisionSamplePoint(
      new Vector2(x, y), PlayerCollisionSampleKind.DirectionLead));
  }
}
