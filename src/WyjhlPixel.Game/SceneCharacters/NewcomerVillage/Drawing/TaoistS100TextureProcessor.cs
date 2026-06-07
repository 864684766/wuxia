using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Game.SceneCharacters.Common;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Drawing;

/// <summary>
/// 道士 S100 纹理后处理：内存填孔/去边 + 绘制阶段浅描边；不修改磁盘 PNG。
/// </summary>
public static class TaoistS100TextureProcessor
{
  /// <summary>加载后在 GPU 纹理上去边并填孔。</summary>
  public static Texture2D Process(Texture2D source, GraphicsDevice device)
  {
    return SceneCharacterNpcTextureProcessor.ProcessTaoistS100(source, device);
  }
}
