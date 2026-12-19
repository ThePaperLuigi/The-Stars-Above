using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace StarsAbove.Projectiles.Bosses.GoddessOfMemory
{
    public class ScytheOfCausalityBigButterfly : ScytheOfCausality
    {
        protected override void OnLifetimeExpired(NPC boss)
        {
            base.OnLifetimeExpired(boss);
            Vector2 direction = boss.HasValidTarget
                ? (Main.player[boss.target].Center - Projectile.Center).SafeNormalize(Vector2.UnitY)
                : Vector2.UnitY;
            Vector2 velocity = direction.RotatedBy(Main.rand.NextFloat(-MathHelper.PiOver4, MathHelper.PiOver4)) * ScytheOfCausalityButterflyBig.FlightSpeed;
            Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, velocity, ModContent.ProjectileType<ScytheOfCausalityButterflyBig>(),
                Projectile.damage, 0f, Main.myPlayer);
        }
    }
}
