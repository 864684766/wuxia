using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Game.SceneCharacters.Common;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Drawing;

/// <summary>
/// 道士 S100 纹理后处理：白底/透明底自动识别，抠白后多遍填孔，不剥光晕以免侵蚀白发。
/// </summary>
public static class TaoistS100TextureProcessor
{
  /// <summary>加载后抠底并修复体内透明孔。</summary>
  public static Texture2D Process(Texture2D source, GraphicsDevice device)
  {
    return SceneCharacterNpcTextureProcessor.ProcessWhiteBackgroundHairSafe(source, device);
  }
}
