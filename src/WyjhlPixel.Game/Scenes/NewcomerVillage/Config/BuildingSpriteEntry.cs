using Microsoft.Xna.Framework;

namespace WyjhlPixel.Game.Scenes.NewcomerVillage.Config;

/// <summary>
/// 建筑在精灵表中的源矩形定义。
/// </summary>
/// <param name="Id">精灵编号。</param>
/// <param name="SourceRect">在 buildSprites 上的裁剪区域。</param>
public readonly record struct BuildingSpriteEntry(int Id, Rectangle SourceRect);
