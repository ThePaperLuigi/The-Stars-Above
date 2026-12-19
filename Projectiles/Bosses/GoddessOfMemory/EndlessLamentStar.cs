using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace StarsAbove.Projectiles.Bosses.GoddessOfMemory
{
    public class EndlessLamentStar : ModProjectile
    {
        private const float ContactRadius = 15f;
        private Projectile portal;

        public override void SetDefaults()
        {
            Projectile.width = 42;
            Projectile.height = 42;
            Projectile.aiStyle = -1;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.alpha = 255;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 480;
        }

        public override bool ShouldUpdatePosition() => false;

        private bool IsPortal(Projectile candidate)
        {
            return candidate != null && candidate.active && candidate.owner == Projectile.owner &&
                candidate.identity == (int)Projectile.ai[0] && candidate.ModProjectile is VoidPortalOscillation;
        }

        public override void AI()
        {
            if (!IsPortal(portal))
            {
                portal = null;
                foreach (Projectile candidate in Main.ActiveProjectiles)
                {
                    if (IsPortal(candidate))
                    {
                        portal = candidate;
                        break;
                    }
                }
            }

            if (portal == null)
            {
                Projectile.hostile = false;
                Projectile.alpha = 255;
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    Projectile.Kill();
                }

                return;
            }

            int time = Math.Max(0, (int)portal.ai[1] - 1);
            Projectile.Center = GetOrbitPosition(portal.Center, Projectile.ai[1], time);
            Projectile.rotation = (Projectile.Center - portal.Center).ToRotation();
            Projectile.hostile = portal.hostile;
            Projectile.alpha = 0;
            Projectile.timeLeft = 480 - time;
        }

        internal static Vector2 GetOrbitPosition(Vector2 center, float startAngle, int time)
        {
            float progress = (1f - MathF.Cos(MathHelper.TwoPi * time / 120f)) * 0.5f;
            float radius = MathHelper.Lerp(100f, 300f, progress);
            float angle = startAngle + MathHelper.TwoPi * time / 180f;
            return center + angle.ToRotationVector2() * radius;
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            Vector2 closestPoint = targetHitbox.ClosestPointInRect(Projectile.Center);
            return Vector2.DistanceSquared(Projectile.Center, closestPoint) <= ContactRadius * ContactRadius;
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return Color.White * Projectile.Opacity;
        }
    }
}
