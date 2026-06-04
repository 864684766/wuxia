namespace WyjhlPixel.Game.SceneCharacters.Common;

/// <summary>
/// 按 NPC 动画规格采样当前时间轴播放状态。
/// </summary>
public static class SceneCharacterNpcAnimationSampler
{
  /// <summary>
  /// 解析播放采样。
  /// </summary>
  /// <param name="elapsedSeconds">累计动画秒数。</param>
  /// <param name="spec">NPC 动画规格。</param>
  /// <returns>播放采样。</returns>
  public static SceneCharacterBreathTimelinePlaybackSample Resolve(
    float elapsedSeconds,
    SceneCharacterNpcAnimationSpec spec)
  {
    var steps = SceneCharacterNpcBreathTimelineCatalog.GetActiveTimelineSteps(spec);
    return SceneCharacterBreathFixedTimelineResolver.Resolve(elapsedSeconds, steps);
  }
}
