using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Game.SceneCharacters.Common;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Drawing;

/// <summary>
/// 农夫纹理后处理（与主角相同：抠底 + 去白边光晕，见 <see cref="SceneCharacterNpcTextureProcessor"/>）。
/// </summary>
public static class FarmerTextureProcessor
{
  /// <summary>
  /// 去除农夫精灵近白背景。
  /// </summary>
  /// <param name="source">原始纹理。</param>
  /// <param name="device">图形设备。</param>
  /// <returns>处理后的纹理。</returns>
  public static Texture2D Process(Texture2D source, GraphicsDevice device)
  {
    return SceneCharacterSpriteTextureProcessor.Process(source, device);
  }
}
