using Microsoft.Xna.Framework;
using StarsAbove.NPCs.GoddessOfMemory;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using static StarsAbove.NPCs.AttackLibrary.AttackLibrary;

namespace StarsAbove.Projectiles.Bosses.GoddessOfMemory
{
    public class CurseOfTheArdorEmitter : ModProjectile
    {
        private const int ShotInterval = 4 * 60;

        public override void SetDefaults()
        {
            Projectile.width = 400;
            Projectile.height = 400;
            Projectile.aiStyle = -1;
            Projectile.penetrate = -1;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 2;
        }

        public override bool ShouldUpdatePosition() => false;

        public override bool? CanDamage() => false;

        public override void AI()
        {
            Projectile.timeLeft = 2;
            int bossIndex = NPC.FindFirstNPC(ModContent.NPCType<GoddessOfMemoryBoss>());
            if (bossIndex < 0 || bossIndex >= Main.maxNPCs || Main.npc[bossIndex].ai[0] == (float)ActionState.Dying)
            {
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    Projectile.Kill();
                }

                return;
            }

            int time = (int)Projectile.ai[1]++;
            Projectile.rotation = MathHelper.TwoPi * time / 40f;
            int volleyTimer = time % ShotInterval;
            if (!Main.dedServ && volleyTimer == 0)
            {
                SoundEngine.PlaySound(SoundID.DD2_EtherianPortalSpawnEnemy, Projectile.Center);
                for (int i = 0; i < 36; i++)
                {
                    Vector2 velocity = Main.rand.NextVector2CircularEdge(1f, 1f) * Main.rand.NextFloat(3f, 10f);
                    Dust dust = Dust.NewDustPerfect(Projectile.Center, DustID.GemSapphire, velocity, 0, Color.White, 1.5f);
                    dust.noGravity = true;
                }
            }

            if (Main.netMode == NetmodeID.MultiplayerClient || volleyTimer != 0)
            {
                return;
            }

            var source = Projectile.GetSource_FromThis();
            for (int i = 0; i < 3; i++)
            {
                float angle = i switch
                {
                    0 => -MathHelper.PiOver2,
                    1 => MathHelper.PiOver4,
                    _ => 3f * MathHelper.PiOver4
                };
                Vector2 direction = angle.ToRotationVector2();
                Vector2 offset = new Vector2(-direction.Y, direction.X) * 14f;
                for (int side = -1; side <= 1; side += 2)
                {
                    Vector2 position = Projectile.Center + side * offset;
                    Projectile.NewProjectile(source, position, direction * 6f, ModContent.ProjectileType<GoddessOfMemoryIceLaser>(),
                        Projectile.damage, 0f, Projectile.owner);
                }
            }
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return Color.White;
        }
    }
}
