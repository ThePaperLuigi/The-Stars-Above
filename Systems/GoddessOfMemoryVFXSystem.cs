using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using StarsAbove.Projectiles.Bosses.GoddessOfMemory;
using StarsAbove.Tiles.GoddessOfMemory;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Graphics.Effects;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Utilities;

namespace StarsAbove.Systems
{
    public class GoddessOfMemoryVFXSystem : ModSystem
    {
        private const int ArenaSearchRadius = 160;
        private const float FinalBackgroundScrollSeconds = 120f;
        private const string ArenaBorderOverlayKey = "StarsAbove:GoddessOfMemoryArenaBorder";
        private readonly List<Point> arenaTiles = new List<Point>();
        private readonly HashSet<Point> checkedArenaSections = new HashSet<Point>();
        private readonly List<Action> deferredFinalArenaDraws = new List<Action>();
        internal Projectile ArenaProjectile;
        private GoddessOfMemoryScreenShaderData shader;
        private Asset<Texture2D> emptyTexture;
        private Asset<Texture2D> finalBackgroundTexture;
        private Asset<Texture2D> finalForegroundTexture;
        private Asset<Effect> finalReflectionEffect;
        private RenderTarget2D finalArenaTerrain;
        private RenderTarget2D finalArenaActors;
        private RenderTargetBinding[] finalArenaOutput;
        private Viewport finalArenaViewport;
        private Rectangle finalArenaScissor;
        private bool drawingFinalArenaTerrain;
        private bool drawingFinalArenaActors;
        private bool active;
        private bool CanDrawArena => active && !Main.gameMenu && !GoddessOfMemoryArenaSystem.IsFinalArena;

        public override void Load()
        {
            if (Main.dedServ)
            {
                return;
            }

            shader = new GoddessOfMemoryScreenShaderData(ModContent.Request<Effect>("StarsAbove/Effects/MiscEffectReverse", AssetRequestMode.ImmediateLoad), "ReversePass");
            emptyTexture = ModContent.Request<Texture2D>("StarsAbove/Projectiles/Empty", AssetRequestMode.ImmediateLoad);
            finalBackgroundTexture = ModContent.Request<Texture2D>("StarsAbove/Projectiles/Bosses/GoddessOfMemory/GoddessOfMemoryBackground", AssetRequestMode.ImmediateLoad);
            finalForegroundTexture = ModContent.Request<Texture2D>("StarsAbove/Projectiles/Bosses/GoddessOfMemory/MemoryPhaseFinalForegroundBG", AssetRequestMode.ImmediateLoad);
            finalReflectionEffect = ModContent.Request<Effect>("StarsAbove/Effects/GoddessOfMemoryReflectionEffect", AssetRequestMode.ImmediateLoad);
            Overlays.Scene[ArenaBorderOverlayKey] = new ArenaBorderOverlay(this);
            On_Main.DrawInfernoRings += DrawInfernoRings;
            On_Main.DoDraw += DrawFrame;
            On_Main.DoDraw_WallsTilesNPCs += DrawArenaTilesAndNPCs;
            On_Main.DoDraw_WallsAndBlacks += DrawFinalArenaBackground;
            On_Main.DoDraw_Tiles_Solid += DrawBackground;
            On_Main.DrawCachedNPCs += DrawCachedNPCs;
            On_Main.DoDraw_DrawNPCsBehindTiles += DrawNPCsBehindTiles;
        }

        private void DrawFrame(On_Main.orig_DoDraw orig, Main self, GameTime gameTime)
        {
            try
            {
                orig(self, gameTime);
            }
            finally
            {
                RestoreFinalArenaOutput();
            }
        }

        private void DrawFinalArenaBackground(On_Main.orig_DoDraw_WallsAndBlacks orig, Main self)
        {
            orig(self);
            if (!GoddessOfMemoryArenaSystem.IsFinalArena)
            {
                return;
            }

            SpriteBatch spriteBatch = Main.spriteBatch;
            Vector2 viewSize = Main.ViewSize;
            Vector2 viewOffset = Main.ViewPosition - Main.screenPosition;
            Texture2D background = finalBackgroundTexture.Value;
            float backgroundScale = GetFinalBackgroundScale(background, viewSize);
            float backgroundWidth = background.Width * backgroundScale;
            float scroll = FinalBackgroundScroll * backgroundWidth;
            Vector2 backgroundPosition = viewOffset + new Vector2(scroll - backgroundWidth, (viewSize.Y - background.Height * backgroundScale) * 0.5f);
            spriteBatch.Draw(background, backgroundPosition, null, Color.White, 0f, Vector2.Zero, backgroundScale, SpriteEffects.None, 0f);
            backgroundPosition.X += backgroundWidth;
            spriteBatch.Draw(background, backgroundPosition, null, Color.White, 0f, Vector2.Zero, backgroundScale, SpriteEffects.None, 0f);

            Texture2D foreground = finalForegroundTexture.Value;
            float floorY = GoddessOfMemoryArenaSystem.FinalArenaReflectionY - Main.screenPosition.Y;
            Vector2 foregroundPosition = new Vector2(viewOffset.X, floorY);
            Vector2 foregroundOrigin = new Vector2(0f, foreground.Height);
            Vector2 foregroundScale = new Vector2(viewSize.X / foreground.Width, 1f);
            spriteBatch.Draw(foreground, foregroundPosition, null, Color.White, 0f, foregroundOrigin, foregroundScale, SpriteEffects.None, 0f);
        }

        private static float FinalBackgroundScroll => Main.GlobalTimeWrappedHourly % FinalBackgroundScrollSeconds / FinalBackgroundScrollSeconds;

        private static float GetFinalBackgroundScale(Texture2D texture, Vector2 viewSize)
        {
            return Math.Max(viewSize.X / texture.Width, viewSize.Y / texture.Height);
        }

        private void DrawArenaTilesAndNPCs(On_Main.orig_DoDraw_WallsTilesNPCs orig, Main self)
        {
            if (!GoddessOfMemoryArenaSystem.IsFinalArena)
            {
                orig(self);
                return;
            }

            BeginFinalArenaTerrain();
            drawingFinalArenaTerrain = true;
            try
            {
                orig(self);
            }
            finally
            {
                drawingFinalArenaTerrain = false;
                deferredFinalArenaDraws.Clear();
            }
        }

        private void BeginFinalArenaTerrain()
        {
            GraphicsDevice device = Main.graphics.GraphicsDevice;
            Viewport viewport = device.Viewport;
            if (finalArenaTerrain == null || finalArenaTerrain.IsDisposed || finalArenaTerrain.IsContentLost ||
                finalArenaActors == null || finalArenaActors.IsDisposed || finalArenaActors.IsContentLost ||
                finalArenaTerrain.Width != viewport.Width || finalArenaTerrain.Height != viewport.Height)
            {
                ReleaseFinalArenaTargets();
                finalArenaTerrain = new RenderTarget2D(device, viewport.Width, viewport.Height);
                finalArenaActors = new RenderTarget2D(device, viewport.Width, viewport.Height);
            }

            Main.spriteBatch.End();
            finalArenaOutput = device.GetRenderTargets();
            finalArenaViewport = viewport;
            finalArenaScissor = device.ScissorRectangle;
            device.SetRenderTarget(finalArenaTerrain);
            device.Clear(Color.Black);
            BeginWorldBatch();
        }

        private void BeginFinalArenaActors()
        {
            GraphicsDevice device = Main.graphics.GraphicsDevice;
            device.SetRenderTarget(finalArenaActors);
            device.Clear(Color.Transparent);
            drawingFinalArenaActors = true;
        }

        private static void BeginWorldBatch()
        {
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.Transform);
        }

        private void DrawCachedNPCs(On_Main.orig_DrawCachedNPCs orig, Main self, List<int> cache, bool behindTiles)
        {
            if (!drawingFinalArenaTerrain || cache.Count == 0)
            {
                orig(self, cache, behindTiles);
                return;
            }

            deferredFinalArenaDraws.Add(() =>
            {
                BeginWorldBatch();
                try
                {
                    orig(self, cache, behindTiles);
                }
                finally
                {
                    Main.spriteBatch.End();
                }
            });
        }

        private void DrawNPCsBehindTiles(On_Main.orig_DoDraw_DrawNPCsBehindTiles orig, Main self)
        {
            if (drawingFinalArenaTerrain)
            {
                deferredFinalArenaDraws.Add(() => orig(self));
                return;
            }

            orig(self);
        }

        private void DrawInfernoRings(On_Main.orig_DrawInfernoRings orig, Main self)
        {
            orig(self);
            if (finalArenaOutput == null)
            {
                return;
            }

            Main.spriteBatch.End();
            bool actorsCaptured = drawingFinalArenaActors;
            RestoreFinalArenaOutput();
            try
            {
                DrawFinalArenaReflection(actorsCaptured);
            }
            finally
            {
                BeginWorldBatch();
            }
        }

        private void RestoreFinalArenaOutput()
        {
            if (finalArenaOutput == null)
            {
                return;
            }

            GraphicsDevice device = Main.graphics.GraphicsDevice;
            device.SetRenderTargets(finalArenaOutput);
            device.Viewport = finalArenaViewport;
            device.ScissorRectangle = finalArenaScissor;
            finalArenaOutput = null;
            drawingFinalArenaActors = false;
        }

        private void DrawFinalArenaReflection(bool actorsCaptured)
        {
            GraphicsDevice device = Main.graphics.GraphicsDevice;
            Viewport viewport = device.Viewport;
            Texture previousActors = device.Textures[1];
            SamplerState previousActorSampler = device.SamplerStates[1];
            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Opaque, SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullNone, null, Matrix.Identity);
            try
            {
                if (actorsCaptured)
                {
                    SetFinalArenaReflectionParameters(viewport);
                    finalReflectionEffect.Value.CurrentTechnique.Passes[0].Apply();
                    device.Textures[1] = finalArenaActors;
                    device.SamplerStates[1] = SamplerState.LinearClamp;
                }

                Main.spriteBatch.Draw(finalArenaTerrain, new Rectangle(0, 0, viewport.Width, viewport.Height), Color.White);
            }
            finally
            {
                Main.spriteBatch.End();
                device.Textures[1] = previousActors;
                device.SamplerStates[1] = previousActorSampler;
            }
        }

        private void SetFinalArenaReflectionParameters(Viewport viewport)
        {
            float reflectionY = GoddessOfMemoryArenaSystem.FinalArenaReflectionY;
            float floorY = reflectionY - Main.screenPosition.Y;
            float intensity = 1f - MathHelper.Clamp((Main.LocalPlayer.Center.Y - reflectionY) / 160f, 0f, 1f);
            Matrix uvToWorld = Matrix.CreateScale(viewport.Width, viewport.Height, 1f) * Matrix.Invert(Main.Transform);
            Matrix mirror = uvToWorld * Matrix.CreateScale(1f, -1f, 1f) * Matrix.CreateTranslation(0f, 2f * floorY, 0f)
                * Main.Transform * Matrix.CreateScale(1f / viewport.Width, 1f / viewport.Height, 1f);

            Effect reflection = finalReflectionEffect.Value;
            reflection.Parameters["uFloorDistance"].SetValue(new Vector3(uvToWorld.M12, uvToWorld.M22, uvToWorld.M42 - floorY));
            reflection.Parameters["uMirrorX"].SetValue(new Vector3(mirror.M11, mirror.M21, mirror.M41));
            reflection.Parameters["uMirrorY"].SetValue(new Vector3(mirror.M12, mirror.M22, mirror.M42));
            reflection.Parameters["uBlurStep"].SetValue(new Vector2(3f) / Main.ViewSize);
            reflection.Parameters["uIntensity"].SetValue(intensity);
        }

        private void DrawBackground(On_Main.orig_DoDraw_Tiles_Solid orig, Main self)
        {
            orig(self);

            if (drawingFinalArenaTerrain)
            {
                drawingFinalArenaTerrain = false;
                BeginFinalArenaActors();
                foreach (Action draw in deferredFinalArenaDraws)
                {
                    draw();
                }

                return;
            }

            if (CanDrawArena)
            {
                DrawArenaPass(Main.spriteBatch, "ReversePass");
            }
        }

        private void DrawArenaPass(SpriteBatch spriteBatch, string passName)
        {
            spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullNone, null, Matrix.Identity);
            try
            {
                Viewport viewport = Main.graphics.GraphicsDevice.Viewport;
                shader.SwapProgram(passName);
                shader.Apply();
                spriteBatch.Draw(emptyTexture.Value, new Rectangle(0, 0, viewport.Width, viewport.Height), Color.White);
            }
            finally
            {
                spriteBatch.End();
            }
        }

        private void SetArenaActive(bool value)
        {
            if (active == value)
            {
                return;
            }

            active = value;
            if (active)
            {
                Overlays.Scene.Activate(ArenaBorderOverlayKey);
            }
            else if (Overlays.Scene[ArenaBorderOverlayKey] != null)
            {
                Overlays.Scene.Deactivate(ArenaBorderOverlayKey);
            }
        }

        private sealed class ArenaBorderOverlay : Overlay
        {
            private readonly GoddessOfMemoryVFXSystem arena;

            public ArenaBorderOverlay(GoddessOfMemoryVFXSystem arena) : base(EffectPriority.VeryLow, RenderLayers.ForegroundWater)
            {
                this.arena = arena;
            }

            public override bool IsVisible() => Mode == OverlayMode.Active && arena.CanDrawArena;

            public override void Activate(Vector2 position, params object[] args)
            {
                Opacity = 1f;
                Mode = OverlayMode.Active;
            }

            public override void Deactivate(params object[] args)
            {
                Opacity = 0f;
                Mode = OverlayMode.FadeOut;
            }

            public override void Update(GameTime gameTime)
            {
            }

            public override void Draw(SpriteBatch spriteBatch)
            {
                spriteBatch.End();
                try
                {
                    arena.DrawArenaPass(spriteBatch, "BorderPass");
                }
                finally
                {
                    BeginWorldBatch();
                }
            }
        }

        public override void PostUpdateProjectiles()
        {
            Projectile selectedProjectile = ArenaProjectile;
            ArenaProjectile = null;
            if (Main.dedServ || GoddessOfMemoryArenaSystem.IsFinalArena)
            {
                SetArenaActive(false);
                return;
            }

            if (selectedProjectile != null && selectedProjectile.active && selectedProjectile.ModProjectile is GoddessOfMemoryArenaPhaseFinal)
            {
                shader.UseProjectile(selectedProjectile);
            }
            else if (TryGetArenaTile(out Point tilePosition, out GoddessOfMemoryArenaTile arenaTile))
            {
                shader.UseTile(tilePosition, arenaTile);
            }
            else
            {
                SetArenaActive(false);
                shader.UseOpacity(0f);
                return;
            }

            shader.UseGlobalOpacity(1f);
            SetArenaActive(true);
        }
        //Hardcode grab the tile of the arena to spawn the arena vfx. Basically moving it out of the tiles and putting it here, the code is about the same
        private bool TryGetArenaTile(out Point position, out GoddessOfMemoryArenaTile arenaTile)
        {
            bool inArena = GoddessOfMemoryArenaSystem.IsActive;
            Vector2 anchor = inArena ? GoddessOfMemoryArenaSystem.ActiveCenter : Main.LocalPlayer.Center;
            Point searchPosition = anchor.ToTileCoordinates();
            int markerType = inArena && GoddessOfMemoryArenaSystem.ActiveIsPhase
                ? GoddessOfMemoryArenaSystem.ActiveArena switch
                {
                    1 => ModContent.TileType<GoddessOfMemoryArenaPhase1Tile>(),
                    2 => ModContent.TileType<GoddessOfMemoryArenaPhase2Tile>(),
                    3 => ModContent.TileType<GoddessOfMemoryArenaPhase3Tile>(),
                    4 => ModContent.TileType<GoddessOfMemoryArenaPhase4Tile>(),
                    _ => ModContent.TileType<GoddessOfMemoryArenaIntermissionTile>()
                }
                : ModContent.TileType<GoddessOfMemoryArenaIntermissionTile>();

            int horizontalRadius = inArena ? GoddessOfMemoryArenaSystem.ActiveIsPhase ? 149 : 49 : ArenaSearchRadius;
            int verticalRadius = inArena ? 49 : ArenaSearchRadius;
            FindArenaTiles(searchPosition, horizontalRadius, verticalRadius);

            position = default;
            arenaTile = null;
            float closestDistance = ArenaSearchRadius * 16f * ArenaSearchRadius * 16f;
            for (int i = arenaTiles.Count - 1; i >= 0; i--)
            {
                Point tilePosition = arenaTiles[i];
                Tile tile = Main.tile[tilePosition.X, tilePosition.Y];
                if (!tile.HasTile || TileLoader.GetTile(tile.TileType) is not GoddessOfMemoryArenaTile candidate)
                {
                    arenaTiles.RemoveAt(i);
                    continue;
                }

                if (inArena && (tile.TileType != markerType || Math.Abs(tilePosition.X - searchPosition.X) > horizontalRadius
                    || Math.Abs(tilePosition.Y - searchPosition.Y) > verticalRadius))
                {
                    continue;
                }

                float distance = Vector2.DistanceSquared(anchor, tilePosition.ToWorldCoordinates());
                if (distance < closestDistance || (distance == closestDistance && arenaTile != null
                    && (tilePosition.X > position.X || (tilePosition.X == position.X && tilePosition.Y > position.Y))))
                {
                    position = tilePosition;
                    arenaTile = candidate;
                    closestDistance = distance;
                }
            }

            if (inArena && arenaTile == null)
            {
                position = searchPosition;
                arenaTile = TileLoader.GetTile(markerType) as GoddessOfMemoryArenaTile;
            }

            return arenaTile != null;
        }

        internal void TrackArenaTile(int i, int j)
        {
            Point position = new Point(i, j);
            if (!arenaTiles.Contains(position))
            {
                arenaTiles.Add(position);
            }
        }

        private void FindArenaTiles(Point position, int horizontalRadius, int verticalRadius)
        {
            int left = Netplay.GetSectionX(Math.Max(1, position.X - horizontalRadius));
            int right = Netplay.GetSectionX(Math.Min(Main.maxTilesX - 2, position.X + horizontalRadius));
            int top = Netplay.GetSectionY(Math.Max(1, position.Y - verticalRadius));
            int bottom = Netplay.GetSectionY(Math.Min(Main.maxTilesY - 2, position.Y + verticalRadius));
            for (int x = left; x <= right; x++)
            {
                for (int y = top; y <= bottom; y++)
                {
                    if ((Main.netMode == NetmodeID.MultiplayerClient && !Main.sectionManager.SectionLoaded(x, y))
                        || !checkedArenaSections.Add(new Point(x, y)) || Main.sectionManager.SectionFramed(x, y))
                    {
                        continue;
                    }
                    WorldGen.GetSectionBounds(x, y, x, y, out int xStart, out int xEnd, out int yStart, out int yEnd);
                    for (int i = xStart; i <= xEnd; i++)
                    {
                        for (int j = yStart; j <= yEnd; j++)
                        {
                            Tile tile = Main.tile[i, j];
                            if (tile.HasTile && TileLoader.GetTile(tile.TileType) is GoddessOfMemoryArenaTile)
                            {
                                TrackArenaTile(i, j);
                            }
                        }
                    }
                }
            }
        }

        public override void ClearWorld()
        {
            ArenaProjectile = null;
            arenaTiles.Clear();
            checkedArenaSections.Clear();
            SetArenaActive(false);
        }

        public override void OnWorldUnload()
        {
            SetArenaActive(false);
            if (Main.dedServ)
            {
                return;
            }

            shader.UseOpacity(0f);
            ReleaseFinalArenaTargets();
        }

        private void ReleaseFinalArenaTargets()
        {
            if (Main.dedServ)
            {
                return;
            }

            if (!Program.IsMainThread)
            {
                Main.QueueMainThreadAction(ReleaseFinalArenaTargets);
                return;
            }

            finalArenaTerrain?.Dispose();
            finalArenaActors?.Dispose();
            finalArenaTerrain = null;
            finalArenaActors = null;
        }

        public override void Unload()
        {
            SetArenaActive(false);
            if (!Main.dedServ)
            {
                On_Main.DrawInfernoRings -= DrawInfernoRings;
                On_Main.DoDraw -= DrawFrame;
                On_Main.DoDraw_WallsTilesNPCs -= DrawArenaTilesAndNPCs;
                On_Main.DoDraw_WallsAndBlacks -= DrawFinalArenaBackground;
                On_Main.DoDraw_Tiles_Solid -= DrawBackground;
                On_Main.DrawCachedNPCs -= DrawCachedNPCs;
                On_Main.DoDraw_DrawNPCsBehindTiles -= DrawNPCsBehindTiles;
            }

            ReleaseFinalArenaTargets();
            shader = null;
            emptyTexture = null;
            finalBackgroundTexture = null;
            finalForegroundTexture = null;
            finalReflectionEffect = null;
        }
    }

    public class GoddessOfMemoryScreenShaderData : ScreenShaderData
    {
        private Asset<Texture2D> maskTexture;
        private Point? tileAnchor;
        private Vector2 position;
        private Vector2 scrollVelocity;
        private float rotation;
        private float scale;
        private float borderScale;
        private int frame;
        private int frameCount;
        private bool flipHorizontally;

        public GoddessOfMemoryScreenShaderData(Asset<Effect> shader, string passName) : base(shader, passName)
        {
        }

        public void UseProjectile(Projectile projectile)
        {
            tileAnchor = null;
            GoddessOfMemoryBackgroundIntermission backgroundProjectile = (GoddessOfMemoryBackgroundIntermission)projectile.ModProjectile;
            maskTexture = ModContent.Request<Texture2D>(projectile.ModProjectile.Texture, AssetRequestMode.ImmediateLoad);
            position = projectile.Center + new Vector2(0f, projectile.gfxOffY);
            scrollVelocity = backgroundProjectile.BackgroundScrollVelocity;
            rotation = projectile.rotation;
            scale = projectile.scale;
            borderScale = backgroundProjectile.BorderScale;
            frame = projectile.frame;
            frameCount = Main.projFrames[projectile.type];
            flipHorizontally = projectile.spriteDirection == -1;
            UseImage(ModContent.Request<Texture2D>(backgroundProjectile.BackgroundTexture, AssetRequestMode.ImmediateLoad), 0, SamplerState.LinearWrap);
            UseImage(maskTexture, 1, SamplerState.LinearClamp);
            UseImage(ModContent.Request<Texture2D>(backgroundProjectile.BorderTexture, AssetRequestMode.ImmediateLoad), 2, SamplerState.LinearClamp);
            UseOpacity(projectile.Opacity);
        }

        public void UseTile(Point tilePosition, GoddessOfMemoryArenaTile arenaTile)
        {
            maskTexture = ModContent.Request<Texture2D>(arenaTile.MaskTexture, AssetRequestMode.ImmediateLoad);
            position = tilePosition.ToWorldCoordinates();
            if (tileAnchor != tilePosition)
            {
                tileAnchor = tilePosition;
                UnifiedRandom random = new UnifiedRandom(unchecked(tilePosition.X * 397 ^ tilePosition.Y));
                scrollVelocity = Vector2.UnitX.RotatedBy(random.NextFloat(MathHelper.TwoPi)) * random.NextFloat(0.01f, 0.1f);
            }
            rotation = Main.GlobalTimeWrappedHourly * 60f * arenaTile.RotationSpeed;
            scale = 1f;
            borderScale = arenaTile.BorderScale;
            frame = 0;
            frameCount = 1;
            flipHorizontally = false;
            UseImage(ModContent.Request<Texture2D>(arenaTile.BackgroundTexture, AssetRequestMode.ImmediateLoad), 0, SamplerState.LinearWrap);
            UseImage(maskTexture, 1, SamplerState.LinearClamp);
            UseImage(ModContent.Request<Texture2D>(arenaTile.BorderTexture, AssetRequestMode.ImmediateLoad), 2, SamplerState.LinearClamp);
            UseOpacity(1f);
        }

        public override void Apply()
        {
            if (maskTexture != null)
            {
                //Reusing the Neon Veil shader here to make a cool final arena
                Texture2D texture = maskTexture.Value;
                int frameHeight = texture.Height / frameCount;
                float maskScale = Math.Max(Math.Abs(scale), 0.0001f);
                Matrix screenToMask = Matrix.Invert(Main.GameViewMatrix.TransformationMatrix);
                screenToMask *= Matrix.CreateTranslation(Main.screenPosition.X - position.X, Main.screenPosition.Y - position.Y, 0f)
                    * Matrix.CreateRotationZ(-rotation)
                    * Matrix.CreateScale((flipHorizontally ? -1f : 1f) / (texture.Width * maskScale), 1f / (frameHeight * maskScale), 1f)
                    * Matrix.CreateTranslation(0.5f, 0.5f, 0f);

                Viewport viewport = Main.graphics.GraphicsDevice.Viewport;
                Shader.Parameters["uViewportSize"].SetValue(new Vector2(viewport.Width, viewport.Height));
                Shader.Parameters["uMaskTransformX"].SetValue(new Vector3(screenToMask.M11, screenToMask.M21, screenToMask.M41));
                Shader.Parameters["uMaskTransformY"].SetValue(new Vector3(screenToMask.M12, screenToMask.M22, screenToMask.M42));
                Shader.Parameters["uMaskFrame"].SetValue(new Vector4(0f, (float)(frame * frameHeight) / texture.Height, 1f, (float)frameHeight / texture.Height));
                Shader.Parameters["uMaskEnabled"].SetValue(scale == 0f ? 0f : 1f);
                Shader.Parameters["uScrollSpeed"].SetValue(scrollVelocity);
                Shader.Parameters["uBorderColor"].SetValue(new Color(255, 248, 201, 100).ToVector4());
                Shader.Parameters["uBorderScale"].SetValue(borderScale);
                Shader.Parameters["uBorderDirection"].SetValue(new Vector2(flipHorizontally ? 1f : -1f, 1f));
            }

            base.Apply();
        }
    }
}
