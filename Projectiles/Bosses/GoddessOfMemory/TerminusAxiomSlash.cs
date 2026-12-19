using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StarsAbove.NPCs.GoddessOfMemory;
using StarsAbove.Systems;
using StarsAbove.Utilities;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.ModLoader;
using static StarsAbove.NPCs.AttackLibrary.AttackLibrary;

namespace StarsAbove.Projectiles.Bosses.GoddessOfMemory
{
    public class TerminusAxiomSlash : ModProjectile
    {
        internal const int CastDuration = 60;
        internal const int SwingDuration = 30;
        internal const float SpawnHeight = 300f;
        private const float SwingRadius = 150f;
        private const float BladeHalfLength = 100f;
        private const float SpriteRotationOffset = MathHelper.Pi - MathHelper.PiOver4;
        private float swingProgress;

        public override void SetDefaults()
        {
            Projectile.width = 22;
            Projectile.height = 22;
            Projectile.aiStyle = -1;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.alpha = 255;
            Projectile.timeLeft = CastDuration + SwingDuration;
        }

        public override bool ShouldUpdatePosition() => false;

        public override void AI()
        {
            int bossIndex = NPC.FindFirstNPC(ModContent.NPCType<GoddessOfMemoryBoss>());
            NPC boss = bossIndex >= 0 && bossIndex < Main.maxNPCs ? Main.npc[bossIndex] : null;
            if (boss == null || boss.ai[2] != Projectile.ai[1] ||
                boss.ai[0] != (float)ActionState.Casting && boss.ai[0] != (float)ActionState.PersistentCast)
            {
                Projectile.hostile = false;
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    Projectile.Kill();
                }

                return;
            }

            if (boss.ai[0] == (float)ActionState.Casting)
            {
                float progress = EaseHelper.OutQuad(MathHelper.Clamp(boss.localAI[3] / CastDuration, 0f, 1f));
                Projectile.Center = boss.Center - Vector2.UnitY * MathHelper.Lerp(SpawnHeight, SwingRadius, progress);
                Projectile.rotation = -MathHelper.PiOver2 + SpriteRotationOffset;
                Projectile.alpha = (int)((1f - progress) * 255f);
                if (!Main.dedServ && boss.localAI[3] < CastDuration && (int)boss.localAI[3] % 6 == 0)
                {
                    for (int i = 0; i < 80; i++)
                    {
                        Vector2 position = boss.Center + (MathHelper.TwoPi * i / 80f).ToRotationVector2() * (SwingRadius + BladeHalfLength);
                        Dust dust = Dust.NewDustPerfect(position, DustID.GemRuby, Vector2.Zero, 0, Color.White, 1.3f);
                        dust.noGravity = true;
                        dust.noLight = false;
                    }
                }
                return;
            }

            int time = Math.Clamp((int)boss.localAI[3] - 1, 0, SwingDuration - 1);
            swingProgress = time / (float)(SwingDuration - 1);
            Projectile.spriteDirection = boss.ai[3] < 0f ? -1 : 1;
            float angle = -MathHelper.PiOver2 + Projectile.spriteDirection * MathHelper.Pi * EaseHelper.OutQuad(swingProgress);
            Projectile.Center = boss.Center + angle.ToRotationVector2() * SwingRadius;
            Projectile.rotation = angle + SpriteRotationOffset;
            Projectile.alpha = 0;
            if (!Main.dedServ && !Projectile.hostile)
            {
                SoundEngine.PlaySound(StarsAboveAudio.SFX_Laevateinn, Projectile.Center);
                ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, ParticleOrchestraType.Excalibur,
                    new ParticleOrchestraSettings { PositionInWorld = Main.rand.NextVector2FromRectangle(Projectile.Hitbox) },
                    Projectile.owner);
            }
            Projectile.hostile = true;
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            Vector2 direction = (Projectile.rotation - SpriteRotationOffset).ToRotationVector2();
            float collisionPoint = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(),
                Projectile.Center - direction * BladeHalfLength, Projectile.Center + direction * BladeHalfLength, Projectile.width, ref collisionPoint);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (Projectile.hostile)
            {
                Texture2D slash = ModContent.Request<Texture2D>("StarsAbove/Projectiles/Generics/StarsAboveSwordEffect").Value;
                Rectangle frame = slash.Frame(1, 4);
                float angle = Projectile.rotation - SpriteRotationOffset;
                Vector2 origin = frame.Size() * 0.5f;
                Vector2 pivot = Projectile.Center - angle.ToRotationVector2() * SwingRadius - Main.screenPosition;
                SpriteEffects effects = Projectile.spriteDirection < 0 ? SpriteEffects.FlipVertically : SpriteEffects.None;
                float opacity = Utils.GetLerpValue(0f, 0.2f, swingProgress, clamped: true) * Utils.GetLerpValue(1f, 0.7f, swingProgress, clamped: true);
                float scale = 2.9f;
                Main.EntitySpriteDraw(slash, pivot, frame, new Color(176, 11, 11) * opacity, angle - Projectile.spriteDirection * MathHelper.PiOver4 * (1f - swingProgress), origin, scale, effects, 0f);
                Main.EntitySpriteDraw(slash, pivot, frame, new Color(234, 69, 69) * opacity * 0.3f, angle, origin, scale, effects, 0f);
                Main.EntitySpriteDraw(slash, pivot, frame, new Color(255, 131, 131) * opacity * 0.5f, angle, origin, scale * 0.975f, effects, 0f);
            }

            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Color.White * Projectile.Opacity,
                Projectile.rotation, texture.Size() * 0.5f, Projectile.scale, SpriteEffects.None, 0f);
            return false;
        }
    }
}
