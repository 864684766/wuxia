using WyjhlPixel.Game.SceneCharacters.Common;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Drawing;

/// <summary>
/// 解析农夫呼吸固定时间轴播放采样。
/// </summary>
public static class NewcomerVillageFarmerBreathTimelinePlaybackResolver
{
  /// <summary>
  /// 解析当前采样。
  /// </summary>
  /// <param name="elapsedSeconds">动画秒数。</param>
  /// <returns>播放采样。</returns>
  public static SceneCharacterBreathTimelinePlaybackSample Resolve(float elapsedSeconds)
  {
    return SceneCharacterBreathFixedTimelineResolver.Resolve(
      elapsedSeconds,
      NewcomerVillageFarmerBreathAnimationConfig.GetActiveTimelineSteps());
  }
}
