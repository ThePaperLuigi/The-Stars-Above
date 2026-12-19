using System;
using Microsoft.Xna.Framework.Media;
using Terraria.UI;
using Terraria.GameContent;
using ReLogic.Content;
using StarsAbove.NPCs.GoddessOfMemory;
using StarsAbove.Systems;
using static Terraria.ModLoader.ModContent;

namespace StarsAbove.UI.CutsceneUI
{
    internal class CutsceneUI : UIState
	{
        // ----- Variables -----
        private float _cutsceneIntroAlpha = 0;
        private float _cutsceneExitAlpha = 0;

        // ----- UI Elements -----
        private UIElement _area;
		private UIVideo _edinGenesisQuasarVideo;
        private UIVideo _nalhaunCutsceneVideo;
        private UIVideo _tsukiCutsceneVideo;
        private UIVideo _tsukiCutsceneVideo2;
        private UIVideo _warriorCutsceneVideo;
        private UIVideo _warriorCutsceneVideo2;
        private UIVideo _starfarerIntroVideo;
        private UIVideo _asphodeneFFVideo;
        private UIVideo _eridaniFFVideo;
        private UIVideo _goddessOfMemoryIntroVideo;
        private UIVideo _goddessOfMemoryPhase2TransitionVideo;
        private GoddessOfMemoryBoss _goddessOfMemoryCutsceneBoss;
        private Color _goddessOfMemoryFadeColor;
        private float _goddessOfMemoryFadeAlpha;
        private Color _goddessOfMemoryPhase2TransitionFadeColor;
        private float _goddessOfMemoryPhase2TransitionFadeAlpha;

        // ----- Asset cache -----
        private readonly static Asset<Texture2D> _edinGenesisQuasarTransitionTexture = Request<Texture2D>("StarsAbove/UI/CutsceneUI/EdinGenesisQuasarTransition");

        // ----- Shorthands -----
        private static BossPlayer BossPlayer => Main.LocalPlayer.GetModPlayer<BossPlayer>();
        private static StarsAbovePlayer StarsAbovePlayer => Main.LocalPlayer.GetModPlayer<StarsAbovePlayer>();

        public override void OnInitialize() 
        {
            _area = new();
            _area.Top.Set(0f, 0f);
            _area.Left.Set(0f, 0f);
            _area.Width.Set(0f, 1f);
            _area.Height.Set(0f, 1f);
            Append(_area);

            _edinGenesisQuasarVideo = new UIVideo(Request<Video>("StarsAbove/Video/EdinGenesisQuasar")) { IntroColor = Color.Transparent };
            _edinGenesisQuasarVideo.Top.Set(0f, 0f);
            _edinGenesisQuasarVideo.Left.Set(0f, 0f);
            _edinGenesisQuasarVideo.Width.Set(0f, 1f);
            _edinGenesisQuasarVideo.Height.Set(0f, 1f);

            _nalhaunCutsceneVideo = new UIVideo(Request<Video>("StarsAbove/Video/NalhaunBossCutscene"));
            _nalhaunCutsceneVideo.Top.Set(0f, 0f);
            _nalhaunCutsceneVideo.Left.Set(0f, 0f);
            _nalhaunCutsceneVideo.Width.Set(0f, 1f);
            _nalhaunCutsceneVideo.Height.Set(0f, 1f);

            _tsukiCutsceneVideo = new UIVideo(Request<Video>("StarsAbove/Video/TsukiyomiBossCutscene")) { IntroColor = Color.White, StartSound = StarsAboveAudio.SFX_TsukiPhaseChange };
            _tsukiCutsceneVideo.Top.Set(0f, 0f);
            _tsukiCutsceneVideo.Left.Set(0f, 0f);
            _tsukiCutsceneVideo.Width.Set(0f, 1f);
            _tsukiCutsceneVideo.Height.Set(0f, 1f);

            _tsukiCutsceneVideo2 = new UIVideo(Request<Video>("StarsAbove/Video/TsukiyomiNovaCutscene"));
            _tsukiCutsceneVideo2.Top.Set(0f, 0f);
            _tsukiCutsceneVideo2.Left.Set(0f, 0f);
            _tsukiCutsceneVideo2.Width.Set(0f, 1f);
            _tsukiCutsceneVideo2.Height.Set(0f, 1f);

            _warriorCutsceneVideo = new UIVideo(Request<Video>("StarsAbove/Video/WarriorIntroCutscene")) { IntroColor = Color.White };
            _warriorCutsceneVideo.Top.Set(0f, 0f);
            _warriorCutsceneVideo.Left.Set(0f, 0f);
            _warriorCutsceneVideo.Width.Set(0f, 1f);
            _warriorCutsceneVideo.Height.Set(0f, 1f);

            _warriorCutsceneVideo2 = new UIVideo(Request<Video>("StarsAbove/Video/WarriorFinalPhaseCutscene")) { IntroColor = Color.White };
            _warriorCutsceneVideo2.Top.Set(0f, 0f);
            _warriorCutsceneVideo2.Left.Set(0f, 0f);
            _warriorCutsceneVideo2.Width.Set(0f, 1f);
            _warriorCutsceneVideo2.Height.Set(0f, 1f);

            _starfarerIntroVideo = new UIVideo(Request<Video>("StarsAbove/Video/StarfarerIntroCutscene")) { IntroColor = Color.White };
            _starfarerIntroVideo.Top.Set(0f, 0f);
            _starfarerIntroVideo.Left.Set(0f, 0f);
            _starfarerIntroVideo.Width.Set(0f, 1f);
            _starfarerIntroVideo.Height.Set(0f, 1f);

            _asphodeneFFVideo = new UIVideo(Request<Video>("StarsAbove/Video/AsphodeneFFTransformation"));
            _asphodeneFFVideo.Top.Set(0f, 0f);
            _asphodeneFFVideo.Left.Set(0f, 0f);
            _asphodeneFFVideo.Width.Set(0f, 1f);
            _asphodeneFFVideo.Height.Set(0f, 1f);

            _eridaniFFVideo = new UIVideo(Request<Video>("StarsAbove/Video/EridaniFFTransformation"));
            _eridaniFFVideo.Top.Set(0f, 0f);
            _eridaniFFVideo.Left.Set(0f, 0f);
            _eridaniFFVideo.Width.Set(0f, 1f);
            _eridaniFFVideo.Height.Set(0f, 1f);

            _goddessOfMemoryIntroVideo = new UIVideo(Request<Video>("StarsAbove/Video/GoddessOfMemoryIntro")) { IntroColor = Color.White };
            _goddessOfMemoryIntroVideo.Width.Set(0f, 1f);
            _goddessOfMemoryIntroVideo.Height.Set(0f, 1f);

            _goddessOfMemoryPhase2TransitionVideo = new UIVideo(Request<Video>("StarsAbove/Video/GoddessOfMemoryPhasechange")) { IntroColor = Color.White };
            _goddessOfMemoryPhase2TransitionVideo.Width.Set(0f, 1f);
            _goddessOfMemoryPhase2TransitionVideo.Height.Set(0f, 1f);
		}

		protected override void DrawSelf(SpriteBatch spriteBatch) 
        {
            // Draw all the other UI Elements first.
			base.DrawSelf(spriteBatch);

            // Get the dimensions of the area
            CalculatedStyle dimensions = _area.GetInnerDimensions();

            // Draw Edin Genesis Quasar
            if (_cutsceneIntroAlpha > 0f)
            {
                // Draw a complete black screen
                spriteBatch.Draw(
                    TextureAssets.MagicPixel.Value,
                    dimensions.Position(),
                    new Rectangle(0, 0, (int)Math.Ceiling(dimensions.Width), (int)Math.Ceiling(dimensions.Height)),
                    Color.Black * _cutsceneIntroAlpha,
                    0f,
                    Vector2.Zero,
                    1f,
                    SpriteEffects.None,
                    0);

                // Draw the texture
                spriteBatch.Draw(
                    _edinGenesisQuasarTransitionTexture.Value,
                    dimensions.Center(),
                    _edinGenesisQuasarTransitionTexture.Value.Bounds,
                    Color.White * _cutsceneIntroAlpha,
                    0f,
                    new Vector2(_edinGenesisQuasarTransitionTexture.Width() * 0.5f, _edinGenesisQuasarTransitionTexture.Height()),
                    1f / Main.UIScale,
                    SpriteEffects.None,
                    0);
            }

            // Draw White screen
            if (_cutsceneExitAlpha > 0f)
            {
                // Draw a complete white screen
                spriteBatch.Draw(
                    TextureAssets.MagicPixel.Value,
                    dimensions.Position(),
                    new Rectangle(0, 0, (int)Math.Ceiling(dimensions.Width), (int)Math.Ceiling(dimensions.Height)),
                    Color.White * _cutsceneExitAlpha,
                    0f,
                    Vector2.Zero,
                    1f,
                    SpriteEffects.None,
                    0);
            }

            // Draw Black screen
            float blackAlpha = Math.Max(BossPlayer.BlackAlpha, Main.LocalPlayer.GetModPlayer<LamentCutscenePlayer>().BlackAlpha);
            if (blackAlpha > 0f)
            {
                // Draw a complete black screen
                spriteBatch.Draw(
                    TextureAssets.MagicPixel.Value,
                    dimensions.Position(),
                    new Rectangle(0, 0, (int)Math.Ceiling(dimensions.Width), (int)Math.Ceiling(dimensions.Height)),
                    Color.Black * blackAlpha,
                    0f,
                    Vector2.Zero,
                    1f,
                    SpriteEffects.None,
                    0);
            }

            // Draw White screen
            if (BossPlayer.WhiteAlpha > 0f)
            {
                // Draw a complete white screen
                spriteBatch.Draw(
                    TextureAssets.MagicPixel.Value,
                    dimensions.Position(),
                    new Rectangle(0, 0, (int)Math.Ceiling(dimensions.Width), (int)Math.Ceiling(dimensions.Height)),
                    Color.White * BossPlayer.WhiteAlpha,
                    0f,
                    Vector2.Zero,
                    1f,
                    SpriteEffects.None,
                    0);
            }

            if (_goddessOfMemoryFadeAlpha > 0f)
            {
                spriteBatch.Draw(TextureAssets.MagicPixel.Value, dimensions.ToRectangle(), _goddessOfMemoryFadeColor * _goddessOfMemoryFadeAlpha);
            }
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            base.Draw(spriteBatch);

            if (_goddessOfMemoryPhase2TransitionFadeAlpha > 0f)
            {
                spriteBatch.Draw(TextureAssets.MagicPixel.Value, _area.GetInnerDimensions().ToRectangle(),
                    _goddessOfMemoryPhase2TransitionFadeColor * _goddessOfMemoryPhase2TransitionFadeAlpha);
            }
        }

        public override void Update(GameTime gameTime)
        {
            _cutsceneIntroAlpha = MathHelper.Clamp(_cutsceneIntroAlpha, 0f, 1f);
            _cutsceneExitAlpha = MathHelper.Clamp(_cutsceneExitAlpha, 0f, 1f);

            AstarteDriver();
            UpdateCutscene(_nalhaunCutsceneVideo, BossPlayer.nalhaunCutsceneProgress, outroWhite: false);
            UpdateCutscene(_tsukiCutsceneVideo, BossPlayer.tsukiCutsceneProgress, outroWhite: false);
            UpdateCutscene(_tsukiCutsceneVideo2, BossPlayer.tsukiCutscene2Progress, outroWhite: true);
            UpdateCutscene(_warriorCutsceneVideo, BossPlayer.warriorCutsceneProgress, outroWhite: true);
            UpdateCutscene(_warriorCutsceneVideo2, BossPlayer.warriorCutsceneProgress2, outroWhite: true);
            UpdateCutscene(_starfarerIntroVideo, BossPlayer.introCutsceneProgress, outroWhite: true);

            if (BossPlayer.introCutsceneProgress == 1)
            {
                StarsAbovePlayer.seenIntroCutscene = true;
            }

            int fireflyProgress = BossPlayer.ffCutsceneProgress;
            int chosenStarfarer = StarsAbovePlayer.chosenStarfarer;
            UpdateCutscene(_asphodeneFFVideo, chosenStarfarer == 1 ? fireflyProgress : 0, outroWhite: true);
            UpdateCutscene(_eridaniFFVideo, chosenStarfarer == 2 ? fireflyProgress : 0, outroWhite: true);

            if (BossPlayer.VideoDuration == 0)
            {
                BossPlayer.BlackAlpha = 0f;
                BossPlayer.WhiteAlpha = 1f;
            }

            BossPlayer.WhiteAlpha -= 0.01f;
            BossPlayer.BlackAlpha -= 0.01f;

            UpdateGoddessOfMemoryCutscene();
            base.Update(gameTime);
        }

        private void UpdateGoddessOfMemoryCutscene()
        {
            int bossIndex = NPC.FindFirstNPC(NPCType<GoddessOfMemoryBoss>());
            var boss = bossIndex >= 0 && bossIndex < Main.maxNPCs ? Main.npc[bossIndex].ModNPC as GoddessOfMemoryBoss : null;
            UpdateGoddessOfMemoryIntroCutscene(boss);
            UpdateGoddessOfMemoryPhase2TransitionCutscene(boss);
        }

        private void UpdateGoddessOfMemoryIntroCutscene(GoddessOfMemoryBoss boss)
        {
            int timeLeft = boss?.IntroCutsceneTimeLeft ?? 0;
            if (timeLeft <= 0)
            {
                ResetGoddessOfMemoryIntroCutscene();
                return;
            }

            UIVideo video = _goddessOfMemoryIntroVideo;
            int cutsceneTimer = GoddessOfMemoryBoss.IntroCutsceneDuration - timeLeft;
            const int fadeDuration = GoddessOfMemoryBoss.CutsceneFadeDuration;
            if (boss != _goddessOfMemoryCutsceneBoss)
            {
                ResetGoddessOfMemoryIntroCutscene();
                if (cutsceneTimer >= fadeDuration)
                {
                    return;
                }

                _goddessOfMemoryCutsceneBoss = boss;
                _area.Append(video);
            }

            if (timeLeft <= fadeDuration || video.FinishedVideo || video.Parent == null)
            {
                RemoveGoddessOfMemoryVideo(video);
                _goddessOfMemoryFadeColor = Color.Black;
                _goddessOfMemoryFadeAlpha = MathHelper.Clamp(_goddessOfMemoryFadeAlpha - 1f / fadeDuration, 0f, 1f);
            }
            else if (cutsceneTimer < fadeDuration && !video.PlaybackRequested)
            {
                _goddessOfMemoryFadeColor = video.IntroColor;
                _goddessOfMemoryFadeAlpha = MathHelper.Clamp(cutsceneTimer / (float)fadeDuration, 0f, 1f);
            }
            else
            {
                video.PlaybackRequested = true;
                _goddessOfMemoryFadeColor = Color.Black;
                _goddessOfMemoryFadeAlpha = 1f;
            }
        }

        private void UpdateGoddessOfMemoryPhase2TransitionCutscene(GoddessOfMemoryBoss boss)
        {
            UIVideo video = _goddessOfMemoryPhase2TransitionVideo;
            const int fadeDuration = GoddessOfMemoryBoss.CutsceneFadeDuration;
            const int videoDuration = GoddessOfMemoryBoss.Phase2TransitionVideoDuration;
            int timeLeft = boss?.Phase2TransitionCutsceneTimeLeft ?? 0;
            if (timeLeft <= 0)
            {
                float timeUntilVideo = boss?.IsCastingPhase2Transition == true ? boss.AI_CastTimerMax - boss.AI_CastTimer : fadeDuration;
                if (timeUntilVideo >= fadeDuration)
                {
                    RemoveGoddessOfMemoryVideo(video);
                    _goddessOfMemoryPhase2TransitionFadeAlpha = 0f;
                    return;
                }

                if (video.Parent == null)
                {
                    _area.Append(video);
                }

                _goddessOfMemoryPhase2TransitionFadeColor = Color.White;
                _goddessOfMemoryPhase2TransitionFadeAlpha = MathHelper.Clamp(1f - timeUntilVideo / fadeDuration, 0f, 1f);
                return;
            }

            int cutsceneTimer = GoddessOfMemoryBoss.Phase2TransitionCutsceneDuration - timeLeft;
            if (cutsceneTimer >= videoDuration)
            {
                RemoveGoddessOfMemoryVideo(video);
                _goddessOfMemoryPhase2TransitionFadeColor = Color.Black;
                _goddessOfMemoryPhase2TransitionFadeAlpha = timeLeft / (float)fadeDuration;
                return;
            }

            if (video.Parent == null)
            {
                _area.Append(video);
            }

            video.PlaybackRequested = true;
            float fadeFromWhite = 1f - cutsceneTimer / (float)fadeDuration;
            float fadeToBlack = 1f - (videoDuration - cutsceneTimer) / (float)fadeDuration;
            bool finishedVideo = video.FinishedVideo;
            _goddessOfMemoryPhase2TransitionFadeColor = finishedVideo || fadeToBlack > 0f ? Color.Black : Color.White;
            _goddessOfMemoryPhase2TransitionFadeAlpha = finishedVideo ? 1f : Math.Max(0f, Math.Max(fadeFromWhite, fadeToBlack));
        }

        internal void ResetGoddessOfMemoryCutscene()
        {
            ResetGoddessOfMemoryIntroCutscene();
            RemoveGoddessOfMemoryVideo(_goddessOfMemoryPhase2TransitionVideo);
            _goddessOfMemoryPhase2TransitionFadeAlpha = 0f;
        }

        private void ResetGoddessOfMemoryIntroCutscene()
        {
            RemoveGoddessOfMemoryVideo(_goddessOfMemoryIntroVideo);
            _goddessOfMemoryCutsceneBoss = null;
            _goddessOfMemoryFadeAlpha = 0f;
        }

        private static void RemoveGoddessOfMemoryVideo(UIVideo video)
        {
            if (video?.Parent != null)
            {
                video.Remove();
                video.Deactivate();
            }
        }

        private void AstarteDriver()
        {
            int progress = StarsAbovePlayer.astarteCutsceneProgress;
            if (progress is > 0 and <= 60)
            {
                _cutsceneIntroAlpha += 0.05f;
            }

            _cutsceneExitAlpha -= 0.02f;
            if (StarsAbovePlayer.WhiteFade >= 20)
            {
                _cutsceneExitAlpha = 1f;
            }

            if (UpdateVideo(_edinGenesisQuasarVideo, progress))
            {
                BossPlayer.WhiteAlpha = 1f;
            }

            if (_edinGenesisQuasarVideo.WaitingForFirstFrame)
            {
                _cutsceneIntroAlpha = 1f;
            }
            else if (progress <= 0)
            {
                _cutsceneIntroAlpha = 0f;
            }
        }

        private void UpdateCutscene(UIVideo video, int progress, bool outroWhite)
        {
            if (progress is > 0 and <= 60)
            {
                if (video.IntroColor == Color.White)
                {
                    BossPlayer.WhiteAlpha += 0.1f;
                }
                else
                {
                    BossPlayer.BlackAlpha += 0.1f;
                }
            }

            if (UpdateVideo(video, progress))
            {
                if (outroWhite)
                {
                    BossPlayer.WhiteAlpha = 1f;
                }
                else
                {
                    BossPlayer.BlackAlpha = 1f;
                }
            }
        }
        private bool UpdateVideo(UIVideo video, int progress)
        {
            bool finished = video.FinishedVideo;
            if (finished || (progress <= 0 && video.Parent != null && !video.PlaybackRequested))
            {
                video.ResetPlayback();
                video.Remove();
            }

            if (progress == 1)
            {
                video.PlaybackRequested = true;
                _area.Append(video);
            }
            else if (progress is > 1 and <= 10 && video.Parent == null)
            {
                _area.Append(video);
            }

            return finished;
        }
    }
}
