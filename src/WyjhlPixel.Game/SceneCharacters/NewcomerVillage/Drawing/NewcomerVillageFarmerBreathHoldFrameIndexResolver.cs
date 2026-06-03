using WyjhlPixel.Game.SceneCharacters.Common;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Drawing;

/// <summary>
/// 硬切模式下解析应绘制的呼吸帧索引。
/// </summary>
internal static class NewcomerVillageFarmerBreathHoldFrameIndexResolver
{
  /// <summary>
  /// 解析帧索引（硬切仅使用 Hold 帧，忽略过渡采样）。
  /// </summary>
  /// <param name="sample">时间轴采样。</param>
  /// <returns>帧索引 0–2。</returns>
  internal static int Resolve(SceneCharacterBreathTimelinePlaybackSample sample)
  {
    int frame = sample.HoldFrameIndex;
    return ClampFrame(frame);
  }

  private static int ClampFrame(int frameIndex)
  {
    if (frameIndex < 0)
      return 0;
    int max = NewcomerVillageFarmerSpriteConfig.BreathFrameCount - 1;
    if (frameIndex > max)
      return max;
    return frameIndex;
  }
}
