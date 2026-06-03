using Microsoft.Xna.Framework.Input;
using WyjhlPixel.Core.Input;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Camera;

/// <summary>
/// 全屏对照模式视图切换（数字 1/2/3）。
/// </summary>
public static class CollisionMapAlignDebugViewModeInput
{
  /// <summary>
  /// 读取本帧是否请求切换视图。
  /// </summary>
  /// <param name="input">输入状态。</param>
  /// <param name="mode">输出视图模式。</param>
  /// <returns>是否切换。</returns>
  public static bool TryReadMode(InputState input, out CollisionMapAlignDebugViewMode mode)
  {
    if (input.IsKeyPressed(Keys.D1))
    {
      mode = CollisionMapAlignDebugViewMode.Overlay;
      return true;
    }
    if (input.IsKeyPressed(Keys.D2))
    {
      mode = CollisionMapAlignDebugViewMode.BaseOnly;
      return true;
    }
    if (input.IsKeyPressed(Keys.D3))
    {
      mode = CollisionMapAlignDebugViewMode.CollisionOnly;
      return true;
    }
    mode = CollisionMapAlignDebugViewMode.Overlay;
    return false;
  }
}
