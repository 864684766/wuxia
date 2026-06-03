using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using WyjhlPixel.Core.Input;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Camera;

/// <summary>
/// 从键盘读取预览用平移方向。
/// </summary>
public static class NewcomerVillageCameraInput
{
  /// <summary>
  /// 读取 WASD / 方向键合成的单位方向（可能为零向量）。
  /// </summary>
  /// <param name="input">输入状态。</param>
  /// <returns>方向向量。</returns>
  public static Vector2 ReadPanDirection(InputState input)
  {
    float x = ReadAxis(input, Keys.A, Keys.Left, Keys.D, Keys.Right);
    float y = ReadAxis(input, Keys.W, Keys.Up, Keys.S, Keys.Down);
    if (x == 0f && y == 0f)
      return Vector2.Zero;
    return Vector2.Normalize(new Vector2(x, y));
  }

  private static float ReadAxis(
    InputState input,
    Keys negativePrimary,
    Keys negativeAlt,
    Keys positivePrimary,
    Keys positiveAlt)
  {
    float v = 0f;
    if (input.IsKeyDown(negativePrimary) || input.IsKeyDown(negativeAlt))
      v -= 1f;
    if (input.IsKeyDown(positivePrimary) || input.IsKeyDown(positiveAlt))
      v += 1f;
    return v;
  }
}
