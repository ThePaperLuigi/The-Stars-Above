using Microsoft.Xna.Framework;
using StarsAbove.NPCs.GoddessOfMemory;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using static StarsAbove.NPCs.AttackLibrary.AttackLibrary;

namespace StarsAbove.Projectiles.Bosses.GoddessOfMemory
{
    public class VoidPortal : ModProjectile
    {
        internal const int FadeInDuration = 2 * 60;
        internal const float OrbitRadius = 300f;
        private const float ContactRadius = 70f;

        public override void SetDefaults()
        {
            Projectile.width = 400;
            Projectile.height = 400;
            Projectile.aiStyle = -1;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.alpha = 255;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 498;
        }

        public override bool ShouldUpdatePosition() => false;

        public override void AI()
        {
            int bossIndex = NPC.FindFirstNPC(ModContent.NPCType<GoddessOfMemoryBoss>());
            if (bossIndex < 0 || bossIndex >= Main.maxNPCs || Main.npc[bossIndex].ai[0] == (float)ActionState.Dying)
            {
                Projectile.hostile = false;
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    Projectile.Kill();
                }

                return;
            }

            NPC boss = Main.npc[bossIndex];
            int time = (int)Projectile.ai[2]++;

            float orbitAngle = Projectile.ai[1] + MathHelper.TwoPi * time / 360f;
            Projectile.Center = boss.Center + orbitAngle.ToRotationVector2() * OrbitRadius;
            Projectile.rotation = MathHelper.TwoPi * time / 40f;
            float fadeIn = Utils.GetLerpValue(0f, FadeInDuration, time, clamped: true);
            float fadeOut = Utils.GetLerpValue(0f, 18f, Projectile.timeLeft - 1, clamped: true);
            Projectile.alpha = (int)MathHelper.Lerp(255f, 0f, Math.Min(fadeIn, fadeOut));
            Projectile.hostile = time >= FadeInDuration && time < FadeInDuration + 360;
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            //Trying circular collision instead
            Vector2 closestPoint = targetHitbox.ClosestPointInRect(Projectile.Center);
            return Vector2.DistanceSquared(Projectile.Center, closestPoint) <= ContactRadius * ContactRadius;
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return Color.White * (1f - Projectile.alpha / 255f);
        }
    }
}
