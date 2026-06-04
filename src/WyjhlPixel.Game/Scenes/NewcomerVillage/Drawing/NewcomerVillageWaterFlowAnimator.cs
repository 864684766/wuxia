using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 根据累计时间选择流水动画帧。
/// </summary>
public sealed class NewcomerVillageWaterFlowAnimator
{
  private float _elapsedSeconds;

  /// <summary>当前应绘制的帧索引。</summary>
  public int FrameIndex { get; private set; }

  /// <summary>推进动画时钟。</summary>
  /// <param name="deltaSeconds">帧间隔秒数。</param>
  public void Advance(float deltaSeconds)
  {
    _elapsedSeconds += deltaSeconds;
    float cycle = NewcomerVillageWaterFlowConfig.CycleSeconds;
    if (cycle <= 0f)
      return;
    float t = _elapsedSeconds % cycle;
    float step = cycle / NewcomerVillageWaterFlowConfig.FrameCount;
    FrameIndex = (int)(t / step) % NewcomerVillageWaterFlowConfig.FrameCount;
  }
}
