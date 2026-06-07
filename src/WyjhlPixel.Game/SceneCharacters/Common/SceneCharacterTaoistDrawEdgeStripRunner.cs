using Microsoft.Xna.Framework;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

namespace WyjhlPixel.Game.SceneCharacters.Common;

/// <summary>
/// 道士 S100 加载阶段边缘清理：只去半透明/彩色 matte，保留中性白发；配合绘制描边。
/// </summary>
internal static class SceneCharacterTaoistDrawEdgeStripRunner
{
  internal static void Run(Color[] pixels, int width, int height)
  {
    BuildingSpriteEdgeAlphaStripper.Strip(pixels, width, height);
    SceneCharacterTaoistMatteFringeStripper.Strip(pixels, width, height);
    SceneCharacterTaoistWhiteHairCoalescer.Coalesce(pixels, width, height);
  }
}
