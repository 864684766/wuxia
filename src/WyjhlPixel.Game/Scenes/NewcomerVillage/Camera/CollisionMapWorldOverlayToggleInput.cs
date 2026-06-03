using Microsoft.Xna.Framework.Input;
using WyjhlPixel.Core.Input;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Camera;

/// <summary>
/// 游戏镜头下碰撞 PNG 叠图开关（N 键）。
/// </summary>
public static class CollisionMapWorldOverlayToggleInput
{
  /// <summary>
  /// 是否在本帧切换世界叠图。
  /// </summary>
  /// <param name="input">输入状态。</param>
  /// <returns>是否切换。</returns>
  public static bool WasTogglePressed(InputState input)
  {
    return input.IsKeyPressed(Keys.N);
  }
}
