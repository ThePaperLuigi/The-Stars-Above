using Microsoft.Xna.Framework;
using StarsAbove.NPCs.GoddessOfMemory;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using static StarsAbove.NPCs.AttackLibrary.AttackLibrary;

namespace StarsAbove.Projectiles.Bosses.GoddessOfMemory
{
    public class GoddessOfMemoryGolemHead : ModProjectile
    {
        internal const float HoverHeight = 165f;

        public override void SetDefaults()
        {
            Projectile.width = 105;
            Projectile.height = 105;
            Projectile.aiStyle = -1;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.alpha = 255;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 480;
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

            int time = (int)++Projectile.ai[1];

            Projectile.Center = boss.Center - Vector2.UnitY * HoverHeight;
            AuthorityOfMemoriesEffects.EmitSpawnDust(Projectile, time - 1);
            Projectile.alpha = (int)MathHelper.Lerp(255f, 0f, MathHelper.Clamp(time / 30f, 0f, 1f));
            Lighting.AddLight(Projectile.Center, Vector3.One * Projectile.Opacity);
            if (Main.netMode != NetmodeID.MultiplayerClient && time == 1)
            {
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero,
                    ModContent.ProjectileType<GoddessOfMemoryGolemEmitter>(), Projectile.damage, 0f, Projectile.owner, Projectile.identity);
            }
        }

        public override void OnKill(int timeLeft)
        {
            AuthorityOfMemoriesEffects.EmitDustBurst(Projectile);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            AuthorityOfMemoriesEffects.DrawProjectile(Projectile);
            return false;
        }
    }
}
