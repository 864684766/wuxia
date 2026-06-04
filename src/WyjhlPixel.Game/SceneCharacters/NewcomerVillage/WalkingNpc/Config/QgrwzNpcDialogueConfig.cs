namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.WalkingNpc.Config;

/// <summary>
/// 与乞丐老人对话参数。
/// </summary>
public static class QgrwzNpcDialogueConfig
{
  /// <summary>可发起对话的最大距离（世界像素，脚底间）。</summary>
  public const float InteractMaxDistancePixels = 52f;

  /// <summary>对话行文案。</summary>
  public static readonly string[] Lines =
  {
    "老朽四处走走，讨口饭吃。",
    "年轻人，这村里路窄，莫要撞着老朽。",
    "忙你的去吧，老朽还得赶路。",
  };
}
