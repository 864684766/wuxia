namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

/// <summary>
/// 新手村流水动画 Content 键。
/// </summary>
public static class NewcomerVillageWaterFlowContentKeys
{
  /// <summary>第 <paramref name="index"/> 帧资源键（0–3）。</summary>
  /// <param name="index">帧序号。</param>
  /// <returns>相对 Content 根目录的路径。</returns>
  public static string FrameKey(int index) =>
    $"Sprites/NewcomerVillage/Water/water_frame_{index}";

  /// <summary>高亮层第 <paramref name="index"/> 帧。</summary>
  public static string HighlightFrameKey(int index) =>
    $"Sprites/NewcomerVillage/Water/water_highlight_frame_{index}";
}
