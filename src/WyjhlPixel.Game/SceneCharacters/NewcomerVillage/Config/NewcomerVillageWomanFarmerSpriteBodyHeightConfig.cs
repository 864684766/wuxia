namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

/// <summary>
/// 农妇各帧身体高度（与农夫一致）。
/// </summary>
public static class NewcomerVillageWomanFarmerSpriteBodyHeightConfig
{
  public static readonly int[] FrameBodyHeightPixels = { 46, 48, 46 };

  public static int Get(int frameIndex)
  {
    if (frameIndex < 0)
      return FrameBodyHeightPixels[0];
    if (frameIndex >= FrameBodyHeightPixels.Length)
      return FrameBodyHeightPixels[^1];
    return FrameBodyHeightPixels[frameIndex];
  }
}
