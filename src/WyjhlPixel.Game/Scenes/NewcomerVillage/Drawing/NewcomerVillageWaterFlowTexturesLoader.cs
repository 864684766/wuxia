using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 从 Content 加载流水动画帧纹理。
/// </summary>
public static class NewcomerVillageWaterFlowTexturesLoader
{
  /// <summary>加载全部流水帧。</summary>
  public static NewcomerVillageWaterFlowTextures Load(ContentManager content)
  {
    int count = NewcomerVillageWaterFlowConfig.FrameCount;
    var frames = new Texture2D[count];
    var highlights = new Texture2D[count];
    for (int i = 0; i < count; i++)
    {
      frames[i] = content.Load<Texture2D>(NewcomerVillageWaterFlowContentKeys.FrameKey(i));
      highlights[i] = content.Load<Texture2D>(
        NewcomerVillageWaterFlowContentKeys.HighlightFrameKey(i));
    }
    return new NewcomerVillageWaterFlowTextures(frames, highlights);
  }
}
