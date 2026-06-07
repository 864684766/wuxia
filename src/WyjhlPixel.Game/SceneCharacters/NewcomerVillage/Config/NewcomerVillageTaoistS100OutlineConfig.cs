using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

/// <summary>
/// 道士 S100 绘制描边（遮盖贴图白边；仅绘制阶段，不修改原图）。
/// </summary>
public static class NewcomerVillageTaoistS100OutlineConfig
{
  /// <summary>是否启用描边。</summary>
  public const bool Enabled = true;

  /// <summary>描边宽度（屏幕像素）。</summary>
  public const int ScreenPixels = 1;

  /// <summary>浅暖灰描边（比纯黑柔和，贴近像素小人常见外轮廓色）。</summary>
  public static readonly Color Color = new Color(148, 142, 132);
}
