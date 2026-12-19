using System;
using ReLogic.Content;
using StarsAbove.Projectiles.StellarNovas.LamentMournDespair;
using Terraria.GameContent;
using Terraria.GameContent.Events;
using Terraria.Graphics;
using Terraria.Graphics.Effects;
using Terraria.Graphics.Shaders;
using Terraria.ID;

namespace StarsAbove.Systems
{
    public class LamentCutsceneSystem : ModSystem
    {
        private const string MonochromeReleaseFilter = "StarsAbove:LamentMonochromeRelease";
        private const int MonochromeFadeDuration = 30;
        private const int BossLightningFadeInDuration = 6;
        private Asset<Texture2D> whiteScreen;
        private Asset<Effect> monochrome;
        private RenderTarget2D scene;
        private readonly Dust[] lifeDrainDust = new Dust[60];
        /*
        private int lifeDrainCirclePhase;
        */
        private bool showedLifeDrainCircle;
        private int monochromeFadeTimeLeft;
        private bool showedMonochrome;
        private LamentLightningEmitter bossLightning;
        private int bossCoffinIdentity;

        private float BossLightningOpacity
        {
            get
            {
                if (bossLightning == null || !bossLightning.Projectile.active || bossLightning.Projectile.ModProjectile != bossLightning)
                {
                    return 0f;
                }

                float elapsed = bossLightning.Projectile.ai[1] - 1f;
                float fadeIn = Utils.GetLerpValue(0f, BossLightningFadeInDuration, elapsed, true);
                float fadeOut = Utils.GetLerpValue(MonochromeFadeDuration, BossLightningFadeInDuration, elapsed, true);
                return fadeIn * fadeOut;
            }
        }

        public override void Load()
        {
            if (Main.dedServ)
            {
                return;
            }

            whiteScreen = ModContent.Request<Texture2D>("StarsAbove/UI/CutsceneUI/WhiteScreen", AssetRequestMode.ImmediateLoad);
            monochrome = ModContent.Request<Effect>("StarsAbove/Effects/LamentMournDespair", AssetRequestMode.ImmediateLoad);
            Filters.Scene[MonochromeReleaseFilter] = new Filter(new ScreenShaderData(monochrome, "MonochromeRelease"), EffectPriority.High);
            Filters.Scene[MonochromeReleaseFilter].Load();
            On_ScreenDarkness.DrawFront += DrawFront;
        }

        public override void Unload()
        {
            if (!Main.dedServ)
            {
                On_ScreenDarkness.DrawFront -= DrawFront;
                StopMonochromeRelease();
                Main.QueueMainThreadAction(() => scene?.Dispose());
            }
        }

        /*
        public override void OnWorldUnload()
        {
            showedMonochrome = false;
            lifeDrainCirclePhase = 0;
            monochromeFadeTimeLeft = 0;
            bossLightning = null;
            if (!Main.dedServ)
            {
                StopMonochromeRelease();
            }
        }
        */
        public override void OnWorldUnload()
        {
            showedMonochrome = false;
            showedLifeDrainCircle = false;
            monochromeFadeTimeLeft = 0;
            bossLightning = null;
            if (!Main.dedServ)
            {
                StopMonochromeRelease();
            }
        }

        private void DrawFront(On_ScreenDarkness.orig_DrawFront orig, SpriteBatch spriteBatch)
        {
            DrawCinematic();
            orig(spriteBatch);
        }

        public override void ModifyTransformMatrix(ref SpriteViewMatrix transform)
        {
            if (!Main.gameMenu)
            {
                transform.Zoom *= 1f + Main.LocalPlayer.GetModPlayer<LamentCutscenePlayer>().Zoom;
            }
        }

        /*
        Replaced with the single flash because the full cutscene either was too fast, or hurt to look at. I dont know they do it in Limbus without it being painful to look at, maybe the blue hue?

        public override void PostUpdateProjectiles()
        {
            if (Main.dedServ)
            {
                return;
            }

            Player player = Main.LocalPlayer;
            LamentCutscenePlayer cutscene = player.GetModPlayer<LamentCutscenePlayer>();
            LamentCoffin coffin = cutscene.CaptureCoffin;
            if (cutscene.DrawMonochrome)
            {
                showedMonochrome = true;
                monochromeFadeTimeLeft = 0;
            }
            else if (showedMonochrome)
            {
                showedMonochrome = false;
                monochromeFadeTimeLeft = MonochromeFadeDuration;
            }
            else if (monochromeFadeTimeLeft > 0)
            {
                monochromeFadeTimeLeft--;
            }

            float monochromeOpacity = Math.Max(monochromeFadeTimeLeft / (float)MonochromeFadeDuration, BossLightningOpacity);
            if (monochromeOpacity > 0f)
            {
                monochrome.Value.Parameters["uLamentOpacity"].SetValue(monochromeOpacity);
                Filter filter = Filters.Scene[MonochromeReleaseFilter];
                if (!filter.IsActive())
                {
                    Filters.Scene.Activate(MonochromeReleaseFilter, player.Center);
                    filter.Opacity = 1f;
                    filter.GetShader().UseGlobalOpacity(1f);
                }
            }
            else
            {
                StopMonochromeRelease();
            }

            if (coffin == null || coffin.CaptureTimer < LamentCoffin.CaptureReturnDuration)
            {
                lifeDrainCirclePhase = 0;
                return;
            }

            int circlePhase = coffin.CaptureTimer < LamentCutscenePlayer.SecondCaptureCutTime ? 1 : 2;
            if (lifeDrainCirclePhase < circlePhase)
            {
                lifeDrainCirclePhase = circlePhase;
                Vector2 center = Vector2.Lerp(coffin.Projectile.Center, player.Center, 0.5f);
                for (int i = 0; i < lifeDrainDust.Length; i++)
                {
                    Vector2 offset = Vector2.UnitX.RotatedBy(MathHelper.TwoPi * i / lifeDrainDust.Length);
                    Dust dust = Dust.NewDustPerfect(center + offset * 18f, DustID.LifeDrain, offset * 12f, 0, default, 3.5f);
                    dust.noGravity = true;
                    lifeDrainDust[i] = dust;
                }
            }
        }
        */
        public override void PostUpdateProjectiles()
        {
            if (Main.dedServ)
            {
                return;
            }

            Player player = Main.LocalPlayer;
            LamentCutscenePlayer cutscene = player.GetModPlayer<LamentCutscenePlayer>();
            LamentCoffin coffin = cutscene.CaptureCoffin;
            if (cutscene.DrawMonochrome)
            {
                showedMonochrome = true;
                monochromeFadeTimeLeft = 0;
            }
            else if (showedMonochrome)
            {
                showedMonochrome = false;
                monochromeFadeTimeLeft = MonochromeFadeDuration;
            }
            else if (monochromeFadeTimeLeft > 0)
            {
                monochromeFadeTimeLeft--;
            }

            float monochromeOpacity = Math.Max(monochromeFadeTimeLeft / (float)MonochromeFadeDuration, BossLightningOpacity);
            if (monochromeOpacity > 0f)
            {
                monochrome.Value.Parameters["uLamentOpacity"].SetValue(monochromeOpacity);
                Filter filter = Filters.Scene[MonochromeReleaseFilter];
                if (!filter.IsActive())
                {
                    Filters.Scene.Activate(MonochromeReleaseFilter, player.Center);
                    filter.Opacity = 1f;
                    filter.GetShader().UseGlobalOpacity(1f);
                }
            }
            else
            {
                StopMonochromeRelease();
            }

            if (coffin == null || coffin.CaptureTimer < LamentCoffin.CaptureReturnDuration)
            {
                showedLifeDrainCircle = false;
                return;
            }

            if (!showedLifeDrainCircle)
            {
                showedLifeDrainCircle = true;
                Vector2 center = Vector2.Lerp(coffin.Projectile.Center, player.Center, 0.5f);
                for (int i = 0; i < lifeDrainDust.Length; i++)
                {
                    Vector2 offset = Vector2.UnitX.RotatedBy(MathHelper.TwoPi * i / lifeDrainDust.Length);
                    Dust dust = Dust.NewDustPerfect(center + offset * 18f, DustID.LifeDrain, offset * 12f, 0, default, 3.5f);
                    dust.noGravity = true;
                    dust.customData = coffin;
                    lifeDrainDust[i] = dust;
                }
            }
        }

        internal void StartBossLightningFlash(LamentLightningEmitter lightning)
        {
            bossLightning = lightning;
            bossCoffinIdentity = Main.LocalPlayer.GetModPlayer<LamentCutscenePlayer>().BossSwingCoffin?.Projectile.identity ?? -1;
        }

        private static void StopMonochromeRelease()
        {
            Filter filter = Filters.Scene[MonochromeReleaseFilter];
            if (filter.IsInUse())
            {
                Filters.Scene.Deactivate(MonochromeReleaseFilter);
                filter.Opacity = 0f;
                filter.GetShader().UseGlobalOpacity(0f);
            }
        }

        /*
        private void DrawCinematic()
        {
            Player player = Main.LocalPlayer;
            LamentCutscenePlayer cutscene = player.GetModPlayer<LamentCutscenePlayer>();
            if (!cutscene.DrawMonochrome || cutscene.CaptureCoffin is not LamentCoffin coffin)
            {
                float opacity = BossLightningOpacity;
                if (opacity > 0f)
                {
                    DrawBossLightningFlash(player, opacity);
                }
                return;
            }

            GraphicsDevice device = Main.graphics.GraphicsDevice;
            Viewport viewport = device.Viewport;
            if (scene == null || scene.IsDisposed || scene.IsContentLost || scene.Width != viewport.Width || scene.Height != viewport.Height)
            {
                scene?.Dispose();
                scene = new RenderTarget2D(device, viewport.Width, viewport.Height);
            }

            SpriteBatch spriteBatch = Main.spriteBatch;
            spriteBatch.End();
            RenderTargetBinding[] output = device.GetRenderTargets();
            Rectangle scissor = device.ScissorRectangle;
            Rectangle bounds = new Rectangle(0, 0, viewport.Width, viewport.Height);
            try
            {
                device.SetRenderTarget(scene);
                device.Clear(Color.White);
                spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Opaque, SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullNone);
                spriteBatch.Draw(whiteScreen.Value, bounds, Color.White);
                spriteBatch.End();

                BeginWorldBatch();
                Color light = Color.White;
                foreach (Projectile projectile in Main.projectile)
                {
                    if (projectile.active && projectile.owner == player.whoAmI && projectile.ModProjectile is LamentDullahan dullahan &&
                        (int)projectile.ai[0] == coffin.Projectile.identity)
                    {
                        dullahan.PreDraw(ref light);
                        break;
                    }
                }
                coffin.DrawCoffin(light);
                spriteBatch.End();

                Main.PlayerRenderer.DrawPlayer(Main.Camera, player, player.VisualPosition, player.fullRotation, player.fullRotationOrigin);

                BeginWorldBatch();
                foreach (Projectile projectile in Main.projectile)
                {
                    if (projectile.active && projectile.owner == player.whoAmI && projectile.ModProjectile is LamentSword sword &&
                        (int)projectile.ai[0] == coffin.Projectile.identity)
                    {
                        sword.DrawSwingDust();
                        sword.PreDraw(ref light);
                        break;
                    }
                }
                if (lifeDrainCirclePhase > 0)
                {
                    foreach (Dust dust in lifeDrainDust)
                    {
                        if (dust != null && dust.active && dust.type == DustID.LifeDrain)
                        {
                            spriteBatch.Draw(TextureAssets.Dust.Value, dust.position - Main.screenPosition, dust.frame,
                                Color.Black, dust.rotation, new Vector2(4f), dust.scale, SpriteEffects.None, 0f);
                        }
                    }
                }
                spriteBatch.End();
            }
            finally
            {
                device.SetRenderTargets(output);
                device.Viewport = viewport;
                device.ScissorRectangle = scissor;
            }

            spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Opaque, SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullNone);
            monochrome.Value.CurrentTechnique.Passes[0].Apply();
            spriteBatch.Draw(scene, bounds, Color.White);
            spriteBatch.End();
            BeginWorldBatch();
        }
        */
        private void DrawCinematic()
        {
            Player player = Main.LocalPlayer;
            LamentCutscenePlayer cutscene = player.GetModPlayer<LamentCutscenePlayer>();
            if (!cutscene.DrawMonochrome || cutscene.CaptureCoffin is not LamentCoffin coffin)
            {
                float opacity = BossLightningOpacity;
                if (opacity > 0f)
                {
                    DrawBossLightningFlash(player, opacity);
                }
                return;
            }

            GraphicsDevice device = Main.graphics.GraphicsDevice;
            Viewport viewport = device.Viewport;
            if (scene == null || scene.IsDisposed || scene.IsContentLost || scene.Width != viewport.Width || scene.Height != viewport.Height)
            {
                scene?.Dispose();
                scene = new RenderTarget2D(device, viewport.Width, viewport.Height);
            }

            SpriteBatch spriteBatch = Main.spriteBatch;
            spriteBatch.End();
            RenderTargetBinding[] output = device.GetRenderTargets();
            Rectangle scissor = device.ScissorRectangle;
            Rectangle bounds = new Rectangle(0, 0, viewport.Width, viewport.Height);
            try
            {
                device.SetRenderTarget(scene);
                spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Opaque, SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullNone);
                spriteBatch.Draw(whiteScreen.Value, bounds, Color.White);
                spriteBatch.End();

                BeginWorldBatch();
                Color light = Color.White;
                foreach (Projectile projectile in Main.projectile)
                {
                    if (projectile.active && projectile.owner == player.whoAmI && projectile.ModProjectile is LamentDullahan dullahan &&
                        (int)projectile.ai[0] == coffin.Projectile.identity)
                    {
                        dullahan.PreDraw(ref light);
                        break;
                    }
                }
                coffin.DrawCoffin(light);
                spriteBatch.End();

                Main.PlayerRenderer.DrawPlayer(Main.Camera, player, player.VisualPosition, player.fullRotation, player.fullRotationOrigin);

                BeginWorldBatch();
                foreach (Projectile projectile in Main.projectile)
                {
                    if (projectile.active && projectile.owner == player.whoAmI && projectile.ModProjectile is LamentSword sword &&
                        (int)projectile.ai[0] == coffin.Projectile.identity)
                    {
                        sword.DrawSwingDust();
                        sword.PreDraw(ref light);
                        break;
                    }
                }
                if (showedLifeDrainCircle)
                {
                    foreach (Dust dust in lifeDrainDust)
                    {
                        if (dust != null && dust.active && dust.type == DustID.LifeDrain && dust.customData == coffin)
                        {
                            spriteBatch.Draw(TextureAssets.Dust.Value, dust.position - Main.screenPosition, dust.frame,
                                Color.Black, dust.rotation, new Vector2(4f), dust.scale, SpriteEffects.None, 0f);
                        }
                    }
                }
                spriteBatch.End();
            }
            finally
            {
                device.SetRenderTargets(output);
                device.Viewport = viewport;
                device.ScissorRectangle = scissor;
            }

            spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Opaque, SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullNone);
            monochrome.Value.CurrentTechnique.Passes[0].Apply();
            spriteBatch.Draw(scene, bounds, Color.White);
            spriteBatch.End();
            BeginWorldBatch();
        }

        private void DrawBossLightningFlash(Player player, float opacity)
        {
            SpriteBatch spriteBatch = Main.spriteBatch;
            spriteBatch.End();

            Color light = Color.White;
            if (player.active && !player.dead && !player.ghost)
            {
                BeginWorldBatch();
                foreach (Projectile projectile in Main.projectile)
                {
                    if (projectile.active && projectile.owner == player.whoAmI && projectile.ModProjectile is LamentDullahan dullahan &&
                        (int)projectile.ai[0] == bossCoffinIdentity)
                    {
                        dullahan.PreDraw(ref light);
                        break;
                    }
                }
                spriteBatch.End();

                Main.PlayerRenderer.DrawPlayer(Main.Camera, player, player.VisualPosition, player.fullRotation, player.fullRotationOrigin);

                BeginWorldBatch();
                foreach (Projectile projectile in Main.projectile)
                {
                    if (projectile.active && projectile.owner == player.whoAmI && projectile.ModProjectile is LamentSword sword &&
                        (int)projectile.ai[0] == bossCoffinIdentity)
                    {
                        sword.PreDraw(ref light);
                        break;
                    }
                }
                spriteBatch.End();
            }

            BeginWorldBatch();
            foreach (Projectile projectile in Main.ActiveProjectiles)
            {
                if (projectile.owner == player.whoAmI && projectile.ModProjectile is LamentLightning bolt &&
                    (int)projectile.localAI[2] == bossLightning.Projectile.identity)
                {
                    bolt.DrawBolt(opacity);
                }
            }
        }

        private static void BeginWorldBatch()
        {
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.Transform);
        }
    }
}
