using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace StarsAbove.Projectiles.Bosses.GoddessOfMemory
{
    public class GoddessOfMemoryGolemEmitter : ModProjectile
    {
        private const int WindupDuration = 60;
        private const int ShotInterval = 10;
        private const int ShotsPerVolley = 4;
        private const int TelegraphLength = 2880;
        private Projectile head;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.DrawScreenCheckFluff[Projectile.type] = TelegraphLength + 50;
        }

        public override void SetDefaults()
        {
            Projectile.width = 2;
            Projectile.height = 2;
            Projectile.aiStyle = -1;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 480;
        }

        public override bool ShouldUpdatePosition() => false;

        private bool IsHead(Projectile candidate)
        {
            return candidate != null && candidate.active && candidate.owner == Projectile.owner &&
                candidate.identity == (int)Projectile.ai[0] && candidate.ModProjectile is GoddessOfMemoryGolemHead;
        }

        public override void AI()
        {
            if (!IsHead(head))
            {
                head = null;
                foreach (Projectile candidate in Main.ActiveProjectiles)
                {
                    if (IsHead(candidate))
                    {
                        head = candidate;
                        break;
                    }
                }
            }

            if (head == null)
            {
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    Projectile.Kill();
                }

                return;
            }

            int time = (int)Projectile.ai[1]++;

            Projectile.Center = head.Center;
            float progress = Utils.GetLerpValue(WindupDuration, 480 - ShotInterval, time, clamped: true);
            Projectile.rotation = -MathHelper.PiOver2 + MathHelper.Pi * progress;
            if (Main.netMode == NetmodeID.MultiplayerClient || time < WindupDuration || (time - WindupDuration) % ShotInterval != 0)
            {
                return;
            }

            var source = Projectile.GetSource_FromThis();
            for (int i = 0; i < ShotsPerVolley; i++)
            {
                float angle = Projectile.rotation + i * MathHelper.PiOver2 + Main.rand.NextFloat(-MathHelper.ToRadians(5f), MathHelper.ToRadians(5f));
                Projectile.NewProjectile(source, Projectile.Center, angle.ToRotationVector2() * 12f, ModContent.ProjectileType<GoddessOfMemoryGolemLaser>(),
                    Projectile.damage, 0f, Projectile.owner);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            int time = (int)Projectile.ai[1] - 1;
            if (time >= 0 && time < WindupDuration)
            {
                float charge = Utils.GetLerpValue(0f, WindupDuration, time, clamped: true);
                for (int i = 0; i < ShotsPerVolley; i++)
                {
                    Vector2 direction = (Projectile.rotation + i * MathHelper.PiOver2).ToRotationVector2();
                    Effects.ThreadOfFateBeam.DrawRedIndicator(Projectile.Center, Projectile.Center + direction * TelegraphLength, charge);
                }
            }

            return false;
        }
    }
}
