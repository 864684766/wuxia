namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

/// <summary>
/// 新手村主角与 NPC 的统一逻辑显示高度（像素，整型）。
/// </summary>
public static class NewcomerVillageCharacterDisplayConfig
{
  /// <summary>
  /// 人物在 640×360 逻辑屏上的目标高度；缩放统一为
  /// <c>LogicalDisplayHeightPixels ÷ 当前帧源矩形高度</c>
  /// （见 <see cref="NewcomerVillageCharacterWorldScaleProvider"/>）。
  /// </summary>
  public const int LogicalDisplayHeightPixels = 44;
}
