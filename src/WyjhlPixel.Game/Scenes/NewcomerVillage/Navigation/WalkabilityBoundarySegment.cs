using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Navigation;

/// <summary>
/// 行走区域与阻挡区域之间的边界线段（世界坐标）。
/// </summary>
/// <param name="Start">起点。</param>
/// <param name="End">终点。</param>
/// <param name="IsWalkableSide">边界可行走侧在起点左/上时为 true。</param>
public readonly record struct WalkabilityBoundarySegment(
  Vector2 Start,
  Vector2 End,
  bool IsWalkableSide);
