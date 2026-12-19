using Microsoft.Xna.Framework.Media;
using ReLogic.Content;
using System;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.UI;

namespace StarsAbove.Systems;

public class UIVideo(Asset<Video> video) : UIElement
{
    private VideoPlayer videoPlayer;
    private Texture2D firstFrame;
    private bool playbackPrepared;
    private int startupTimer;

    internal bool PlaybackRequested { get; set; }
    internal bool WaitingForFirstFrame => PlaybackRequested && videoPlayer?.State != MediaState.Playing;
    internal bool FinishedVideo => StartupTimedOut || PlaybackStopped;
    internal Color IntroColor { get; init; } = Color.Black;
    internal SoundStyle? StartSound { get; init; }
    public Color BackgroundColor { get; set; } = Color.Black;

    private bool StartupTimedOut => startupTimer >= 120;
    private bool PlaybackStopped => playbackPrepared && videoPlayer.State == MediaState.Stopped;

    public override void OnDeactivate()
    {
        ResetPlayback();
        videoPlayer?.Dispose();
        videoPlayer = null;
    }

    internal void ResetPlayback()
    {
        videoPlayer?.Stop();
        firstFrame = null;
        playbackPrepared = false;
        startupTimer = 0;
        PlaybackRequested = false;
    }

    public override void Update(GameTime gameTime)
    {
        if (!playbackPrepared && video.IsLoaded && video.Value is Video clip)
        {
            videoPlayer ??= new();
            videoPlayer.IsMuted = true;
            videoPlayer.Play(clip);
            videoPlayer.Pause();
            playbackPrepared = true;
        }

        if (WaitingForFirstFrame)
        {
            startupTimer++;
        }
    }
//If the video doesn't load right away (first load, etc) waits
    protected override void DrawSelf(SpriteBatch spriteBatch)
    {
        bool startingPlayback = videoPlayer?.State == MediaState.Paused;
        if (startingPlayback && !StartupTimedOut)
        {
            firstFrame ??= videoPlayer.GetTexture();
        }

        if (!PlaybackRequested || PlaybackStopped)
        {
            return;
        }

        Texture2D frameTexture = null;
        if (!StartupTimedOut)
        {
            frameTexture = startingPlayback ? firstFrame : videoPlayer?.GetTexture();
        }
        CalculatedStyle dimensions = GetDimensions();

        spriteBatch.Draw(
            TextureAssets.MagicPixel.Value,
            dimensions.Position(),
            new Rectangle(0, 0, (int)Math.Ceiling(dimensions.Width), (int)Math.Ceiling(dimensions.Height)),
            frameTexture == null ? IntroColor : BackgroundColor,
            0f,
            Vector2.Zero,
            1f,
            SpriteEffects.None,
            0);

        if (frameTexture == null)
        {
            return;
        }

        float scale = Math.Min(dimensions.Width / frameTexture.Width, dimensions.Height / frameTexture.Height);
        spriteBatch.Draw(
            frameTexture,
            dimensions.Center(),
            frameTexture.Bounds,
            Color.White,
            0f,
            frameTexture.Size() * 0.5f,
            scale,
            SpriteEffects.None,
            0f);

        if (startingPlayback)
        {
            firstFrame = null;
            videoPlayer.IsMuted = false;
            videoPlayer.Resume();
            SoundEngine.PlaySound(StartSound);
        }
    }
}
