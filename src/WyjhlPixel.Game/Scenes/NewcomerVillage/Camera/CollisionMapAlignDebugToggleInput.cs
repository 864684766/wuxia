using Microsoft.Xna.Framework.Input;
using WyjhlPixel.Core.Input;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Camera;

/// <summary>
/// 碰撞图全屏对照模式开关输入。
/// </summary>
public static class CollisionMapAlignDebugToggleInput
{
  /// <summary>
  /// 是否在本帧切换对照模式。
  /// </summary>
  /// <param name="input">输入状态。</param>
  /// <returns>是否切换。</returns>
  public static bool WasTogglePressed(InputState input)
  {
    return input.IsKeyPressed(Keys.M) || input.IsKeyPressed(Keys.F3);
  }
}
