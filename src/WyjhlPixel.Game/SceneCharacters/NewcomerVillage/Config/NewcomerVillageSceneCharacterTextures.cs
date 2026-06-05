using Microsoft.Xna.Framework.Graphics;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

/// <summary>
/// 新手村场景人物运行时纹理集。
/// </summary>
/// <param name="Farmer">农夫。</param>
/// <param name="WomanFarmer">农妇。</param>
/// <param name="FishermanS124">钓翁 S124。</param>
/// <param name="TaoistS100">道士 S100。</param>
public readonly record struct NewcomerVillageSceneCharacterTextures(
  Texture2D Farmer,
  Texture2D WomanFarmer,
  Texture2D FishermanS124,
  Texture2D TaoistS100);
