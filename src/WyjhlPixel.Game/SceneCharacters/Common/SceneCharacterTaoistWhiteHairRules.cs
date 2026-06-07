using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.SceneCharacters.Common;

/// <summary>
/// 道士须发识别：去边时跳过中性白发，避免误删。
/// </summary>
internal static class SceneCharacterTaoistWhiteHairRules
{
  private const byte WhiteHairMinChannel = 230;
  private const int WhiteHairMaxSpread = 35;
  private const byte NeutralHairMinChannel = 220;
  private const int NeutralHairMaxSpread = 8;

  internal static bool IsWhiteHairFamily(Color color)
  {
    if (color.A == 0)
      return false;
    int minRgb = System.Math.Min(color.R, System.Math.Min(color.G, color.B));
    int spread = System.Math.Max(color.R, System.Math.Max(color.G, color.B)) - minRgb;
    if (minRgb >= WhiteHairMinChannel && spread <= WhiteHairMaxSpread)
      return true;
    return minRgb >= NeutralHairMinChannel && spread <= NeutralHairMaxSpread;
  }
}
