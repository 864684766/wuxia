using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

/// <summary>
/// 宝箱摆放与状态配置。
/// </summary>
/// <param name="Id">宝箱编号。</param>
/// <param name="WorldPosition">宝箱底部中心世界坐标。</param>
/// <param name="State">宝箱开关状态。</param>
/// <param name="Contents">宝箱内容说明。</param>
public readonly record struct TreasureChestEntry(
  int Id,
  Vector2 WorldPosition,
  TreasureChestState State,
  string Contents);
