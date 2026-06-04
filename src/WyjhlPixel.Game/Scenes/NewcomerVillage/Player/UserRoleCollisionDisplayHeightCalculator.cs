using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Player;

/// <summary>
/// 计算主角站立帧在世界中的显示高度（用于碰撞中心）。
/// </summary>
public static class UserRoleCollisionDisplayHeightCalculator
{
  /// <summary>
  /// 按朝向取站立帧世界高度（像素）。
  /// </summary>
  /// <param name="facing">面朝方向。</param>
  /// <returns>世界高度。</returns>
  public static float GetIdleWorldHeight(PlayerFacing facing)
  {
    var (frame, _) = UserRoleFrameResolver.Resolve(
      facing, UserRoleSpriteConfig.IdleColumnIndex);
    return NewcomerVillageCharacterDisplayConfig.LogicalDisplayHeightPixels;
  }
}
