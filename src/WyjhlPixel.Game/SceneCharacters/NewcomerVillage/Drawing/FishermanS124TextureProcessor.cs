using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Game.SceneCharacters.Common;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Drawing;

/// <summary>
/// 钓翁纹理后处理：保守抠纯白底 + 与主角相同的去白边光晕（保留白须）。
/// </summary>
public static class FishermanS124TextureProcessor
{
  /// <summary>
  /// 加载后抠图与描边清理。
  /// </summary>
  public static Texture2D Process(Texture2D source, GraphicsDevice device)
  {
    return SceneCharacterNpcTextureProcessor.ProcessConservativeWhiteKey(source, device);
  }
}
