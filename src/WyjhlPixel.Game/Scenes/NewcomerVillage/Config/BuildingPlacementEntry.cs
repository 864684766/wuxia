using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

/// <summary>
/// 建筑在地图上的摆放（世界坐标为贴图底部中心）。
/// </summary>
/// <param name="SpriteId">精灵编号。</param>
/// <param name="WorldPosition">世界坐标（底部中心）。</param>
public readonly record struct BuildingPlacementEntry(int SpriteId, Vector2 WorldPosition);
