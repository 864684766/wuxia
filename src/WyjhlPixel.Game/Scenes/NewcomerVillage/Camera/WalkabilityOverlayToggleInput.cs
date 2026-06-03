using Microsoft.Xna.Framework.Input;
using WyjhlPixel.Core.Input;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Camera;

/// <summary>
/// 行走边界调试 overlay 开关输入。
/// </summary>
public static class WalkabilityOverlayToggleInput
{
  /// <summary>
  /// 是否在本帧切换 overlay。
  /// </summary>
  /// <param name="input">输入状态。</param>
  /// <returns>是否切换。</returns>
  public static bool WasTogglePressed(InputState input)
  {
    return input.IsKeyPressed(Keys.B);
  }
}
