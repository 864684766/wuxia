using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

/// <summary>
/// 主角移动与显示参数。
/// </summary>
public static class NewcomerVillagePlayerConfig
{
  /// <summary>世界移动速度（像素/秒）。</summary>
  public const float MoveSpeed = 100f;

  /// <summary>旧版统一缩放（已由 <see cref="NewcomerVillagePlayerWorldScaleProvider"/> 按帧取代）。</summary>
  public const float WorldScale = 0.15f;

  /// <summary>行走动画帧间隔（秒）。</summary>
  public const float WalkFrameSeconds = 0.12f;

  /// <summary>初始出生点（世界坐标，底边中心）。</summary>
  public static readonly Vector2 SpawnPosition = new(627f, 720f);

  /// <summary>距地图边缘的最小留白（世界像素）。</summary>
  public const float MapEdgeMargin = 24f;
}
