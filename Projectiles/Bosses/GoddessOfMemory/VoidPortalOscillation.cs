using Microsoft.Xna.Framework;
using StarsAbove.NPCs.GoddessOfMemory;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using static StarsAbove.NPCs.AttackLibrary.AttackLibrary;

namespace StarsAbove.Projectiles.Bosses.GoddessOfMemory
{
    public class VoidPortalOscillation : ModProjectile
    {
        private const int StarCount = 5;
        private const float ContactRadius = 35f;

        public override void SetDefaults()
        {
            Projectile.width = 200;
            Projectile.height = 200;
            Projectile.aiStyle = -1;
            Projectile.friendly = false;
            Projectile.hostile = true;
            Projectile.penetrate = -1;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 480;
        }

        public override bool ShouldUpdatePosition() => false;

        public override void AI()
        {
            bool followTarget = Projectile.ai[0] > 0f;
            int bossIndex = followTarget ? (int)Projectile.ai[0] - 1 : NPC.FindFirstNPC(ModContent.NPCType<GoddessOfMemoryBoss>());
            if (bossIndex < 0 || bossIndex >= Main.maxNPCs || !Main.npc[bossIndex].active ||
                Main.npc[bossIndex].type != ModContent.NPCType<GoddessOfMemoryBoss>() || Main.npc[bossIndex].ai[0] == (float)ActionState.Dying)
            {
                Projectile.hostile = false;
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    Projectile.Kill();
                }

                return;
            }

            int time = (int)Projectile.ai[1]++;

            NPC boss = Main.npc[bossIndex];
            if (followTarget && boss.HasValidTarget)
            {
                Projectile.Center = Projectile.Center.MoveTowards(Main.player[boss.target].Center, 2f);
                if (Main.netMode == NetmodeID.Server && time % 30 == 0)
                {
                    Projectile.netUpdate = true;
                }
            }

            Projectile.hostile = true;
            Projectile.rotation = MathHelper.TwoPi * time / 40f;
            if (Main.netMode != NetmodeID.MultiplayerClient && time == 0)
            {
                int type = ModContent.ProjectileType<EndlessLamentStar>();
                for (int i = 0; i < StarCount; i++)
                {
                    float startAngle = i * MathHelper.TwoPi / StarCount;
                    Vector2 position = EndlessLamentStar.GetOrbitPosition(Projectile.Center, startAngle, time);
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), position, Vector2.Zero,
                        type, Projectile.damage, 0f, Projectile.owner, Projectile.identity, startAngle);
                }
            }
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            //Trying circular collision instead
            Vector2 closestPoint = targetHitbox.ClosestPointInRect(Projectile.Center);
            return Vector2.DistanceSquared(Projectile.Center, closestPoint) <= ContactRadius * ContactRadius;
        }

        public override void OnKill(int timeLeft)
        {
            AuthorityOfMemoriesEffects.EmitDustBurst(Projectile);
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return Color.White;
        }
    }
}
