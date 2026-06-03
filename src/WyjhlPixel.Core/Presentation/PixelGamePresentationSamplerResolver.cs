using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Core.Graphics;

namespace WyjhlPixel.Core.Presentation;

/// <summary>
/// 根据呈现方式选择最终离屏画面的采样方式。
/// </summary>
public static class PixelGamePresentationSamplerResolver
{
  /// <summary>
  /// 解析最终呈现采样器。
  /// </summary>
  /// <param name="states">图形状态集合。</param>
  /// <param name="fillWindow">是否最大化窗口（仍用整数倍呈现）。</param>
  /// <returns>采样器。</returns>
  public static SamplerState Resolve(
    OwnedGraphicsStates states,
    bool fillWindow)
  {
    _ = fillWindow;
    return states.PointClamp;
  }
}
