namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

/// <summary>
/// 农夫各帧身体高度（230×153 精灵表实测）。
/// </summary>
public static class NewcomerVillageFarmerSpriteBodyHeightConfig
{
  public static readonly int[] FrameBodyHeightPixels = { 45, 45, 45 };

  public static int Get(int frameIndex)
  {
    if (frameIndex < 0)
      return FrameBodyHeightPixels[0];
    if (frameIndex >= FrameBodyHeightPixels.Length)
      return FrameBodyHeightPixels[^1];
    return FrameBodyHeightPixels[frameIndex];
  }
}
