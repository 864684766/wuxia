using Microsoft.Xna.Framework.Graphics;

namespace WyjhlPixel.Game.SceneCharacters.Common;

/// <summary>
/// 场景人物精灵加载后处理（与主角相同链路，见 <see cref="SceneCharacterNpcTextureProcessor"/>）。
/// </summary>
public static class SceneCharacterSpriteTextureProcessor
{
  /// <summary>
  /// 去除近白背景、清理描边光晕、强制不透明（与 UserRole 一致）。
  /// </summary>
  public static Texture2D Process(Texture2D source, GraphicsDevice device)
  {
    return SceneCharacterNpcTextureProcessor.Process(source, device);
  }
}
