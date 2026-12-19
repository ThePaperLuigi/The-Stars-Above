using Microsoft.Xna.Framework;
using StarsAbove.NPCs.GoddessOfMemory;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using static StarsAbove.NPCs.AttackLibrary.AttackLibrary;

namespace StarsAbove.Projectiles.Bosses.GoddessOfMemory
{
    public class ScytheOfCausalityButterflyBig : ScytheOfCausalityButterfly
    {
        internal const float FlightSpeed = 5f;
        private const float TurnSpeed = MathHelper.Pi / 90f;

        protected override int Lifetime => 480;
        protected override Vector2 SpriteOrigin => new Vector2(76f, 75f);

        private static NPC GetActiveBoss()
        {
            int bossIndex = NPC.FindFirstNPC(ModContent.NPCType<GoddessOfMemoryBoss>());
            return bossIndex >= 0 && bossIndex < Main.maxNPCs && Main.npc[bossIndex].ai[0] != (float)ActionState.Dying ? Main.npc[bossIndex] : null;
        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 80;
            Projectile.height = 68;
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
            Projectile.velocity = angle.ToRotationVector2() * FlightSpeed;
        }

        protected override void OnLifetimeExpired()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                return;
            }

            var source = Projectile.GetSource_FromThis();
            for (int i = 0; i < 8; i++)
            {
                Vector2 velocity = (i * MathHelper.PiOver4).ToRotationVector2() * 4f;
                Projectile.NewProjectile(source, Projectile.Center, velocity, ModContent.ProjectileType<ScytheOfCausalityButterfly>(),
                    Projectile.damage, 0f, Main.myPlayer);
            }
        }

        public override void OnKill(int timeLeft)
        {
            if (Projectile.ai[1] >= Lifetime - FadeOutDuration && GetActiveBoss() != null)
            {
                ScytheOfCausality.PlayBurst(Projectile.Center);
            }
        }
    }
}
