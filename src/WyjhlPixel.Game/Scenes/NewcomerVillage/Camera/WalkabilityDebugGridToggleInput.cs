using Microsoft.Xna.Framework.Input;
using WyjhlPixel.Core.Input;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Camera;

/// <summary>
/// 区块编号网格开关输入。
/// </summary>
public static class WalkabilityDebugGridToggleInput
{
  /// <summary>
  /// 是否在本帧切换区块网格。
  /// </summary>
  /// <param name="input">输入状态。</param>
  /// <returns>是否切换。</returns>
  public static bool WasTogglePressed(InputState input)
  {
    return input.IsKeyPressed(Keys.G);
  }
}
