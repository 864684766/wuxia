using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Game.SceneCharacters.Common;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Drawing;

/// <summary>
/// 农妇纹理后处理（woman-farmer.png）：外缘抠白底 + 去光晕 + 填内孔 + 腿缝镂空。
/// </summary>
public static class WomanFarmerTextureProcessor
{
  /// <summary>
  /// 加载后抠图与描边清理。
  /// </summary>
  public static Texture2D Process(Texture2D source, GraphicsDevice device)
  {
    return SceneCharacterNpcTextureProcessor.ProcessInteriorWhitePreserving(source, device);
  }
}
