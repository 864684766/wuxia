using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace WyjhlPixel.Game.SceneCharacters.Common;

/// <summary>
/// 根据时间轴采样驱动 NPC 帧绘制（硬切 / 插帧 Hold / 叠化）。
/// </summary>
public static class SceneCharacterNpcAnimationRenderer
{
  /// <summary>
  /// 执行本帧绘制。
  /// </summary>
  /// <param name="spriteBatch">批绘制器。</param>
  /// <param name="sample">时间轴采样。</param>
  /// <param name="spec">NPC 动画规格。</param>
  /// <param name="worldBottomCenter">世界脚底。</param>
  /// <param name="cameraZoom">相机缩放。</param>
  /// <param name="layerDepth">层深度。</param>
  /// <param name="drawFrame">单帧绘制委托。</param>
  public static void Execute(
    SpriteBatch spriteBatch,
    SceneCharacterBreathTimelinePlaybackSample sample,
    SceneCharacterNpcAnimationSpec spec,
    Vector2 worldBottomCenter,
    float cameraZoom,
    float layerDepth,
    SceneCharacterNpcFrameDrawer drawFrame)
  {
    if (ShouldUseCrossfade(sample, spec))
      DrawCrossfade(spriteBatch, sample, spec, worldBottomCenter, cameraZoom, layerDepth, drawFrame);
    else
      DrawHardCut(spriteBatch, sample, spec, worldBottomCenter, cameraZoom, layerDepth, drawFrame);
  }

  private static bool ShouldUseCrossfade(
    SceneCharacterBreathTimelinePlaybackSample sample,
    SceneCharacterNpcAnimationSpec spec)
  {
    if (spec.TransitionMode != SceneCharacterBreathTransitionMode.Crossfade)
      return false;
    return sample.IsTransition;
  }

  private static void DrawHardCut(
    SpriteBatch spriteBatch,
    SceneCharacterBreathTimelinePlaybackSample sample,
    SceneCharacterNpcAnimationSpec spec,
    Vector2 worldBottomCenter,
    float cameraZoom,
    float layerDepth,
    SceneCharacterNpcFrameDrawer drawFrame)
  {
    int frame = ClampFrameIndex(sample.HoldFrameIndex, spec.FrameCount);
    drawFrame(spriteBatch, frame, 255, worldBottomCenter, cameraZoom, layerDepth);
  }

  private static void DrawCrossfade(
    SpriteBatch spriteBatch,
    SceneCharacterBreathTimelinePlaybackSample sample,
    SceneCharacterNpcAnimationSpec spec,
    Vector2 worldBottomCenter,
    float cameraZoom,
    float layerDepth,
    SceneCharacterNpcFrameDrawer drawFrame)
  {
    int from = ClampFrameIndex(sample.FromFrameIndex, spec.FrameCount);
    int to = ClampFrameIndex(sample.ToFrameIndex, spec.FrameCount);
    if (from == to)
    {
      drawFrame(spriteBatch, from, 255, worldBottomCenter, cameraZoom, layerDepth);
      return;
    }
    byte a0 = ToAlpha(1f - sample.TransitionBlendT);
    byte a1 = ToAlpha(sample.TransitionBlendT);
    drawFrame(spriteBatch, from, a0, worldBottomCenter, cameraZoom, layerDepth);
    drawFrame(spriteBatch, to, a1, worldBottomCenter, cameraZoom, layerDepth);
  }

  private static int ClampFrameIndex(int frameIndex, int frameCount)
  {
    if (frameIndex < 0)
      return 0;
    int max = System.Math.Max(1, frameCount) - 1;
    if (frameIndex > max)
      return max;
    return frameIndex;
  }

  private static byte ToAlpha(float value)
  {
    int v = (int)(value * 255f);
    if (v < 0)
      return 0;
    if (v > 255)
      return 255;
    return (byte)v;
  }
}
