using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;

namespace StarsAbove.Projectiles.Bosses.GoddessOfMemory
{
    public class BossChaoticConstellationAttackStar : BossConstellationAttackStar
    {
        protected override float DetonationRadius => 180f;
        protected override float ExplosionRingSpeed => 7.5f;

        protected override void SpawnExplosionEffects()
        {
            Vector2 center = Projectile.Center;
            for (int i = 0; i < 72; i++)
            {
                Vector2 velocity = Main.rand.NextVector2Circular(30f, 30f);
                Dust flame = Dust.NewDustPerfect(center, DustID.Torch, velocity, 0, default, Main.rand.NextFloat(2f, 3.5f));
                flame.noGravity = true;
            }

            for (int i = 0; i < 48; i++)
            {
                Vector2 velocity = Main.rand.NextVector2Circular(18f, 18f);
                Dust smoke = Dust.NewDustPerfect(center, DustID.Smoke, velocity, 100, default, Main.rand.NextFloat(1.5f, 2.5f));
                smoke.noGravity = true;
            }

            IEntitySource source = Projectile.GetSource_FromThis();
            for (int i = 0; i < 8; i++)
            {
                Vector2 direction = (i * MathHelper.PiOver4).ToRotationVector2();
                Vector2 position = center + direction * 24f - new Vector2(24f);
                Gore.NewGore(source, position, direction * 7.5f, Main.rand.Next(61, 64), 1.5f);
            }
        }
    }
}
