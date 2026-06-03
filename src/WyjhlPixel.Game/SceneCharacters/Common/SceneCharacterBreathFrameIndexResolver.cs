namespace WyjhlPixel.Game.SceneCharacters.Common;

/// <summary>
/// 将动画时钟映射为呼吸帧索引（乒乓：0→1→2→1…）。
/// </summary>
public static class SceneCharacterBreathFrameIndexResolver
{
  /// <summary>
  /// 解析当前应显示的帧索引。
  /// </summary>
  /// <param name="elapsedSeconds">已播放时长。</param>
  /// <param name="frameSeconds">单帧时长。</param>
  /// <param name="frameCount">总帧数。</param>
  /// <returns>帧索引 [0, frameCount)。</returns>
  public static int Resolve(float elapsedSeconds, float frameSeconds, int frameCount)
  {
    int period = frameCount * 2 - 2;
    int step = ResolveStep(elapsedSeconds, frameSeconds, period);
    return MapStepToFrame(step, frameCount, period);
  }

  private static int ResolveStep(float elapsed, float frameSeconds, int period)
  {
    int raw = (int)(elapsed / frameSeconds);
    if (period <= 0)
      return 0;
    return raw % period;
  }

  private static int MapStepToFrame(int step, int frameCount, int period)
  {
    if (step < frameCount)
      return step;
    return period - step;
  }
}
