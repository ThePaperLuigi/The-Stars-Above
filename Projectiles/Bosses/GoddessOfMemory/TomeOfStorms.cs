using Microsoft.Xna.Framework;
using StarsAbove.NPCs.GoddessOfMemory;
using StarsAbove.Systems;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using static StarsAbove.NPCs.AttackLibrary.AttackLibrary;

namespace StarsAbove.Projectiles.Bosses.GoddessOfMemory
{
    public class TomeOfStorms : ModProjectile
    {
        private const float CircleSpacing = TomeOfStormsCircle.ExplosionRadius * 3f;
        private const int CirclesPerRow = 20;

        private Vector2 circleOrigin;

        public override void SetDefaults()
        {
            Projectile.width = 40;
            Projectile.height = 40;
            Projectile.aiStyle = -1;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.alpha = 255;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 135;
        }

        public override void AI()
        {
            int bossIndex = NPC.FindFirstNPC(ModContent.NPCType<GoddessOfMemoryBoss>());
            if (bossIndex < 0 || bossIndex >= Main.maxNPCs || Main.npc[bossIndex].ai[0] == (float)ActionState.Dying)
            {
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    Projectile.Kill();
                }

                return;
            }

            int time = (int)++Projectile.ai[1];

            if (Main.netMode != NetmodeID.MultiplayerClient && (time == 1 || time == TomeOfStormsCircle.ActivationDelay * 2 + 1))
            {
                if (time == 1)
                {
                    circleOrigin = GoddessOfMemoryArenaSystem.ActiveCenter;
                }

                float rowOffset = time == 1 ? 0f : CircleSpacing * 0.5f;
                for (int i = 0; i < CirclesPerRow; i++)
                {
                    float horizontalOffset = (i - (CirclesPerRow - 1) * 0.5f) * CircleSpacing + rowOffset;
                    Vector2 position = circleOrigin + new Vector2(horizontalOffset, -960f);
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), position, Vector2.Zero,
                        ModContent.ProjectileType<TomeOfStormsCircle>(), Projectile.damage, 0f, Main.myPlayer);
                }
            }

            NPC boss = Main.npc[bossIndex];
            int facing = boss.direction < 0 ? -1 : 1;
            Projectile.Center = boss.Center + new Vector2(facing * 70f, -12f);
            float opacity = MathHelper.Clamp((135 - time) / 15f, 0f, 1f);
            Projectile.alpha = (int)((1f - opacity) * 255f);
            if (!Main.dedServ && time % 3 == 0 && Projectile.alpha < 255)
            {
                for (int i = 0; i < 2; i++)
                {
                    Vector2 position = Projectile.Center + Main.rand.NextVector2Circular(14f, 8f);
                    Vector2 velocity = new Vector2(facing * Main.rand.NextFloat(0.8f, 2.8f), Main.rand.NextFloat(-3.5f, -1f));
                    Dust dust = Dust.NewDustPerfect(position, DustID.FireworkFountain_Red, velocity, 0, Color.White, 1f - Projectile.alpha / 255f);
                    dust.noGravity = true;
                }
            }
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return Color.White * (1f - Projectile.alpha / 255f);
        }
    }
}
