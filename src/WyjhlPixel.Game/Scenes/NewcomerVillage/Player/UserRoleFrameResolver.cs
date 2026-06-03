using Microsoft.Xna.Framework;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Player;

/// <summary>
/// 根据朝向与动画列解析 UserRole 源矩形。
/// </summary>
public static class UserRoleFrameResolver
{
  /// <summary>
  /// 解析当前帧源矩形与是否水平翻转。
  /// </summary>
  /// <param name="facing">面朝方向。</param>
  /// <param name="animColumn">动画列（0–2）。</param>
  /// <returns>源矩形与翻转标记。</returns>
  public static (Rectangle Source, bool FlipHorizontal) Resolve(
    PlayerFacing facing,
    int animColumn)
  {
    int row = ResolveRow(facing);
    int col = System.Math.Clamp(animColumn, 0, UserRoleSpriteConfig.FramesPerDirection - 1);
    bool flip = facing == PlayerFacing.Left;
    var frames = UserRoleFrameAtlas.GetRowFrames(row);
    return (frames[col], flip);
  }

  private static int ResolveRow(PlayerFacing facing)
  {
    return facing switch
    {
      PlayerFacing.Up => UserRoleSpriteConfig.UpRowIndex,
      PlayerFacing.Right or PlayerFacing.Left => UserRoleSpriteConfig.RightRowIndex,
      _ => UserRoleSpriteConfig.DownRowIndex,
    };
  }
}
