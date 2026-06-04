using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.WalkingNpc;

/// <summary>
/// 由移动方向解析面朝。
/// </summary>
public static class QgrwzNpcFacingFromDirectionResolver
{
  /// <summary>
  /// 解析四向朝向。
  /// </summary>
  public static QgrwzNpcFacing Resolve(Vector2 direction)
  {
    if (direction == Vector2.Zero)
      return QgrwzNpcFacing.Down;
    if (System.MathF.Abs(direction.X) > System.MathF.Abs(direction.Y))
      return direction.X > 0f ? QgrwzNpcFacing.Right : QgrwzNpcFacing.Left;
    return direction.Y > 0f ? QgrwzNpcFacing.Down : QgrwzNpcFacing.Up;
  }

  /// <summary>
  /// 面向目标脚底。
  /// </summary>
  public static QgrwzNpcFacing ResolveToward(Vector2 fromFeet, Vector2 toFeet)
  {
    var delta = toFeet - fromFeet;
    if (delta.LengthSquared() < 0.01f)
      return QgrwzNpcFacing.Down;
    delta.Normalize();
    return Resolve(delta);
  }
}
