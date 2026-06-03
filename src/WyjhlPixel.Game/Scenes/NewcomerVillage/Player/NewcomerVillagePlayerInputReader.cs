using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using WyjhlPixel.Core.Input;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Player;

/// <summary>
/// 读取主角移动输入方向。
/// </summary>
public static class NewcomerVillagePlayerInputReader
{
  /// <summary>
  /// 读取归一化移动向量（无输入为零向量）。
  /// </summary>
  /// <param name="input">输入状态。</param>
  /// <returns>移动方向。</returns>
  public static Vector2 ReadMoveDirection(InputState input)
  {
    float x = ReadAxis(input, Keys.A, Keys.D, Keys.Left, Keys.Right);
    float y = ReadAxis(input, Keys.W, Keys.S, Keys.Up, Keys.Down);
    if (x == 0f && y == 0f)
      return Vector2.Zero;
    var dir = new Vector2(x, y);
    return Vector2.Normalize(dir);
  }

  private static float ReadAxis(
    InputState input,
    Keys negative,
    Keys positive,
    Keys negativeAlt,
    Keys positiveAlt)
  {
    float value = 0f;
    if (input.IsKeyDown(negative) || input.IsKeyDown(negativeAlt))
      value -= 1f;
    if (input.IsKeyDown(positive) || input.IsKeyDown(positiveAlt))
      value += 1f;
    return value;
  }
}
