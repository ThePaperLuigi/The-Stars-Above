using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace StarsAbove.Projectiles.Bosses.GoddessOfMemory
{
    public class GoddessOfMemorySkeletronBoss : ScytheOfCausalityButterfly
    {
        private const float TurnSpeed = MathHelper.Pi / 90f;

        protected override int Lifetime => 480;
        protected override Vector3 LightColor => Vector3.One;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = (int)(105 * 0.7f);
            Projectile.height = (int)(105 * 0.7f);
        }

        public override void AI()
        {
            base.AI();
            if (!Projectile.active)
            {
                return;
            }

            AuthorityOfMemoriesEffects.EmitSpawnDust(Projectile, (int)Projectile.ai[1] - 1);
            if (!Main.dedServ && Projectile.localAI[0] == 0f)
            {
                SoundEngine.PlaySound(SoundID.Roar with { Volume = SoundID.Roar.Volume * 0.5f, MaxInstances = 0 }, Projectile.Center);
                Projectile.localAI[0] = 1f;
            }

            Projectile.rotation = 0.32f * Projectile.ai[1];
        }

        protected override void UpdateFlight(NPC boss)
        {
            if (!boss.HasValidTarget)
            {
                return;
            }

            Vector2 towardTarget = Main.player[boss.target].Center - Projectile.Center;
            if (towardTarget == Vector2.Zero)
            {
                return;
            }

            float angle = Projectile.velocity.ToRotation();
            float turn = MathHelper.WrapAngle(towardTarget.ToRotation() - angle);
            angle += MathHelper.Clamp(turn, -TurnSpeed, TurnSpeed);
            Projectile.velocity = angle.ToRotationVector2() * ScytheOfCausalityButterflyBig.FlightSpeed;
        }

        public override void OnKill(int timeLeft)
        {
            AuthorityOfMemoriesEffects.EmitDustBurst(Projectile);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            default(Effects.RedTrail).Draw(Projectile, 1f - Projectile.alpha / 255f);
            AuthorityOfMemoriesEffects.DrawProjectile(Projectile);
            return false;
        }
    }
}
