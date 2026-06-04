using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.WalkingNpc;

/// <summary>
/// 乞丐老人世界缩放（按当前帧裁剪高度，与主角同高）。
/// </summary>
public static class QgrwzNpcWorldScaleProvider
{
  /// <summary>
  /// 按源矩形高度计算 scale。
  /// </summary>
  /// <param name="sourcePixelHeight">当前帧源矩形高度。</param>
  /// <returns>世界缩放。</returns>
  public static float Get(int sourcePixelHeight) =>
    NewcomerVillageCharacterWorldScaleProvider.FromSourceHeight(sourcePixelHeight);
}
