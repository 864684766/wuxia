using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using WyjhlPixel.Game.SceneCharacters.Common;
using WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Config;

namespace WyjhlPixel.Game.SceneCharacters.NewcomerVillage.Drawing;

/// <summary>
/// 按时间轴采样绘制农夫呼吸（硬切或叠化）。
/// </summary>
internal static class NewcomerVillageFarmerBreathTimelinePlaybackExecutor
{
  /// <summary>
  /// 执行绘制。
  /// </summary>
  /// <param name="spriteBatch">批绘制器。</param>
  /// <param name="texture">纹理。</param>
  /// <param name="sample">播放采样。</param>
  /// <param name="worldFeet">脚底。</param>
  /// <param name="cameraZoom">相机缩放。</param>
  /// <param name="layerDepth">层深度。</param>
  internal static void Execute(
    SpriteBatch spriteBatch,
    Texture2D texture,
    SceneCharacterBreathTimelinePlaybackSample sample,
    Vector2 worldFeet,
    float cameraZoom,
    float layerDepth)
  {
    if (ShouldUseCrossfade(sample))
      DrawCrossfade(spriteBatch, texture, sample, worldFeet, cameraZoom, layerDepth);
    else
      DrawHardCut(spriteBatch, texture, sample, worldFeet, cameraZoom, layerDepth);
  }

  private static bool ShouldUseCrossfade(SceneCharacterBreathTimelinePlaybackSample sample)
  {
    if (NewcomerVillageFarmerBreathAnimationConfig.TransitionMode
        != SceneCharacterBreathTransitionMode.Crossfade)
      return false;
    return sample.IsTransition;
  }

  private static void DrawHardCut(
    SpriteBatch spriteBatch,
    Texture2D texture,
    SceneCharacterBreathTimelinePlaybackSample sample,
    Vector2 worldFeet,
    float cameraZoom,
    float layerDepth)
  {
    int frame = NewcomerVillageFarmerBreathHoldFrameIndexResolver.Resolve(sample);
    NewcomerVillageFarmerBreathHoldFrameDrawer.Draw(
      spriteBatch, texture, frame, worldFeet, cameraZoom, layerDepth);
  }

  private static void DrawCrossfade(
    SpriteBatch spriteBatch,
    Texture2D texture,
    SceneCharacterBreathTimelinePlaybackSample sample,
    Vector2 worldFeet,
    float cameraZoom,
    float layerDepth)
  {
    var blend = new SceneCharacterBreathAdjacentFrameBlendSample(
      sample.FromFrameIndex,
      sample.ToFrameIndex,
      sample.TransitionBlendT);
    NewcomerVillageFarmerBreathCrossfadeBlendExecutor.Execute(
      spriteBatch, texture, blend, worldFeet, cameraZoom, layerDepth);
  }
}
