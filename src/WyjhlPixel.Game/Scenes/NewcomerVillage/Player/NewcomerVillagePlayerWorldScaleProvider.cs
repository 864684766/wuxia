using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Player;

/// <summary>
/// 主角世界缩放（与 NPC 共用 <see cref="NewcomerVillageCharacterWorldScaleProvider"/>）。
/// </summary>
public static class NewcomerVillagePlayerWorldScaleProvider
{
  /// <summary>
  /// 按源矩形高度计算缩放。
  /// </summary>
  /// <param name="sourcePixelHeight">当前帧源矩形高。</param>
  /// <returns>世界 scale。</returns>
  public static float Get(int sourcePixelHeight) =>
    NewcomerVillageCharacterWorldScaleProvider.FromSourceHeight(sourcePixelHeight);
}
