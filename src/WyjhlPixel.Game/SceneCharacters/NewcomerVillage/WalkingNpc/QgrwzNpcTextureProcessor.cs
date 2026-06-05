using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Game.SceneCharacters.Common;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.WalkingNpc;

/// <summary>
/// 乞丐纹理后处理：外缘抠白底、保留白发 + 去光晕 + 填内孔 + 腿缝镂空；原图 Alpha=0 区域永久保留透明。
/// </summary>
public static class QgrwzNpcTextureProcessor
{
  /// <summary>
  /// 加载后抠图与描边清理。
  /// </summary>
  public static Texture2D Process(Texture2D source, GraphicsDevice device)
  {
    return SceneCharacterNpcTextureProcessor.ProcessInteriorWhitePreserving(source, device);
  }
}
