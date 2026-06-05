namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

/// <summary>
/// 道士 S100 各帧身体高度（230×153 白底 PNG 实测）。
/// </summary>
public static class NewcomerVillageTaoistS100SpriteBodyHeightConfig
{
  public static readonly int[] FrameBodyHeightPixels = { 46, 45, 46, 46 };

  public static int Get(int frameIndex)
  {
    if (frameIndex < 0)
      return FrameBodyHeightPixels[0];
    if (frameIndex >= FrameBodyHeightPixels.Length)
      return FrameBodyHeightPixels[^1];
    return FrameBodyHeightPixels[frameIndex];
  }
}
