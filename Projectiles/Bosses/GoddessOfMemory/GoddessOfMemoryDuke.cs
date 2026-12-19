using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StarsAbove.NPCs.GoddessOfMemory;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using static StarsAbove.NPCs.AttackLibrary.AttackLibrary;

namespace StarsAbove.Projectiles.Bosses.GoddessOfMemory
{
    public class GoddessOfMemoryDuke : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = (int)(200 * 0.7f);
            Projectile.height = (int)(200 * 0.7f);
            Projectile.aiStyle = -1;
            Projectile.hostile = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 480;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
        }

        public override bool ShouldUpdatePosition() => false;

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

            NPC boss = Main.npc[bossIndex];

            int time = (int)Projectile.ai[1]++;

            int orbitIndex = (int)Projectile.ai[2];
            if (!Main.dedServ && orbitIndex == 0 && time == 0)
            {
                SoundEngine.PlaySound(SoundID.Roar with { Volume = SoundID.Roar.Volume * 0.5f, MaxInstances = 0 }, boss.Center);
            }

            float direction = orbitIndex == 1 ? -1f : 1f;
            float angle = direction * MathHelper.TwoPi * time / 120f;
            float radius = orbitIndex switch
            {
                0 => 700f,
                1 => 1100f,
                _ => 1400f
            };
            Projectile.Center = boss.Center + angle.ToRotationVector2() * radius;
            AuthorityOfMemoriesEffects.EmitSpawnDust(Projectile, time);
            Projectile.rotation = angle + direction * MathHelper.PiOver2;
            Projectile.spriteDirection = Projectile.rotation.ToRotationVector2().X < 0f ? -1 : 1;
            Lighting.AddLight(Projectile.Center, Vector3.One);

            if (Main.netMode != NetmodeID.MultiplayerClient && --Projectile.localAI[0] <= 0f)
            {
                Vector2 velocity = Main.rand.NextVector2CircularEdge(1f, 1f) * Main.rand.NextFloat(4f, 9f);
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, velocity,
                    ModContent.ProjectileType<GoddessOfMemoryDukeBubbles>(), Projectile.damage, 0f, Projectile.owner);
                Projectile.localAI[0] = Main.rand.Next(9, 19);
            }
        }

        public override void OnKill(int timeLeft)
        {
            AuthorityOfMemoriesEffects.EmitDustBurst(Projectile);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            AuthorityOfMemoriesEffects.DrawProjectile(Projectile, Projectile.spriteDirection < 0 ? SpriteEffects.FlipVertically : SpriteEffects.None);
            return false;
        }
    }
}
