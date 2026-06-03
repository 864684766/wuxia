using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Player;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

/// <summary>
/// 提供主角站立帧世界显示高度，供 NPC 等高缩放。
/// </summary>
public static class NewcomerVillagePlayerIdleWorldHeightProvider
{
  /// <summary>
  /// 获取朝下站立帧的世界高度（像素）。
  /// </summary>
  /// <returns>世界高度。</returns>
  public static float Get()
  {
    return UserRoleCollisionDisplayHeightCalculator.GetIdleWorldHeight(
      PlayerFacing.Down);
  }
}
