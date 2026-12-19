using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StarsAbove.NPCs.GoddessOfMemory;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using static StarsAbove.NPCs.AttackLibrary.AttackLibrary;

namespace StarsAbove.Projectiles.Bosses.GoddessOfMemory
{
    public class RailgunOfSymphonicsAxe : ModProjectile
    {
        private const float InitialRadius = 140f;
        private const float ExpansionSpeed = 1.5f;
        private const float SpriteRotationOffset = MathHelper.Pi - MathHelper.PiOver4;
        private static readonly Vector2 SpriteOrigin = new Vector2(99f, 100f);

        private static NPC GetActiveBoss()
        {
            int bossIndex = NPC.FindFirstNPC(ModContent.NPCType<GoddessOfMemoryBoss>());
            return bossIndex >= 0 && bossIndex < Main.maxNPCs && Main.npc[bossIndex].ai[0] != (float)ActionState.Dying ? Main.npc[bossIndex] : null;
        }

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 20;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 3;
        }

        public override void SetDefaults()
        {
            Projectile.width = 24;
            Projectile.height = 24;
            Projectile.aiStyle = -1;
            Projectile.hostile = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 360;
        }

        public override bool ShouldUpdatePosition() => false;

        public override void AI()
        {
            int time = (int)Projectile.ai[1]++;
            NPC boss = GetActiveBoss();
            if (boss == null)
            {
                Projectile.Kill();
                return;
            }

            float radius = InitialRadius + ExpansionSpeed * time;
            float angle = -MathHelper.PiOver2 - 20.4f / ExpansionSpeed * MathF.Log(radius / InitialRadius);
            Projectile.Center = boss.Center + angle.ToRotationVector2() * radius;
            Projectile.rotation = -MathHelper.Pi + SpriteRotationOffset - 0.65f * time;
            float opacity = MathHelper.Clamp(Projectile.timeLeft / 30f, 0f, 1f);
            Projectile.alpha = (int)((1f - opacity) * 255f);

            if (!Main.dedServ && time == 0)
            {
                SoundEngine.PlaySound(SoundID.Item1 with { MaxInstances = 0 }, Projectile.Center);
            }
        }

        public override bool? CanDamage() => GetActiveBoss() != null;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            Vector2 direction = (Projectile.rotation - SpriteRotationOffset).ToRotationVector2();
            float collisionPoint = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(),
                Projectile.Center - direction * 55f, Projectile.Center + direction * 68f, Projectile.width, ref collisionPoint);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            default(Effects.RedTrail).Draw(Projectile, 1f - Projectile.alpha / 255f);

            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor),
                Projectile.rotation, SpriteOrigin, Projectile.scale, SpriteEffects.None, 0f);
            return false;
        }

        public override Color? GetAlpha(Color lightColor) => Color.White * (1f - Projectile.alpha / 255f);
    }
}
