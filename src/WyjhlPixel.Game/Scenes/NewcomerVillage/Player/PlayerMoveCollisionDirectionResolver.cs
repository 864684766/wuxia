using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Player;

/// <summary>
/// 由分轴位移向量解析移动碰撞方向。
/// </summary>
public static class PlayerMoveCollisionDirectionResolver
{
  /// <summary>
  /// 从单轴位移解析行进方向；零向量返回 <see cref="PlayerMoveCollisionDirection.None"/>。
  /// </summary>
  /// <param name="axisDelta">单轴位移（仅 X 或仅 Y 非零）。</param>
  /// <returns>行进方向。</returns>
  public static PlayerMoveCollisionDirection FromAxisDelta(Vector2 axisDelta)
  {
    if (axisDelta.X > 0f)
      return PlayerMoveCollisionDirection.Right;
    if (axisDelta.X < 0f)
      return PlayerMoveCollisionDirection.Left;
    if (axisDelta.Y > 0f)
      return PlayerMoveCollisionDirection.Down;
    if (axisDelta.Y < 0f)
      return PlayerMoveCollisionDirection.Up;
    return PlayerMoveCollisionDirection.None;
  }
}
