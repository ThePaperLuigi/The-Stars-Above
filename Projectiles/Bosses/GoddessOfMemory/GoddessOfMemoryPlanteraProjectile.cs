using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace StarsAbove.Projectiles.Bosses.GoddessOfMemory
{
    public class GoddessOfMemoryPlanteraProjectile : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = (int)(22 * 0.7f);
            Projectile.height = (int)(22 * 0.7f);
            Projectile.aiStyle = -1;
            Projectile.hostile = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 180;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            Lighting.AddLight(Projectile.Center, Vector3.One);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            AuthorityOfMemoriesEffects.DrawProjectile(Projectile);
            return false;
        }
    }
}
