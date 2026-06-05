namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

/// <summary>
/// 钓翁各帧身体高度（230×66 精灵表实测）。
/// </summary>
public static class NewcomerVillageFishermanS124SpriteBodyHeightConfig
{
  public static readonly int[] FrameBodyHeightPixels = { 38, 46, 36, 38 };

  public static int Get(int frameIndex)
  {
    if (frameIndex < 0)
      return FrameBodyHeightPixels[0];
    if (frameIndex >= FrameBodyHeightPixels.Length)
      return FrameBodyHeightPixels[^1];
    return FrameBodyHeightPixels[frameIndex];
  }
}
