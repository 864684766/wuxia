namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Drawing;

/// <summary>
/// 深度排序绘制项类型。
/// </summary>
public enum WorldDepthDrawKind
{
  /// <summary>建筑脚底阴影（先于建筑绘制）。</summary>
  BuildingShadow = 0,

  /// <summary>建筑精灵。</summary>
  Building = 1,

  /// <summary>宝箱精灵。</summary>
  Chest = 2,

  /// <summary>主角精灵。</summary>
  Player = 3,

  /// <summary>场景 NPC（与主角同队列按 Y 排序）。</summary>
  SceneCharacter = 4,

  /// <summary>自由行走 NPC（乞丐老人）。</summary>
  WalkingNpc = 5,
}
