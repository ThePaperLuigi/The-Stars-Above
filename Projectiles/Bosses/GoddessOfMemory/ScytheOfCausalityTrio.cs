using Microsoft.Xna.Framework;
using StarsAbove.NPCs.GoddessOfMemory;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using static StarsAbove.NPCs.AttackLibrary.AttackLibrary;

namespace StarsAbove.Projectiles.Bosses.GoddessOfMemory
{
    public class ScytheOfCausalityTrio : ModProjectile
    {
        private const int DropInterval = 60;

        private static NPC GetActiveBoss()
        {
            int bossIndex = NPC.FindFirstNPC(ModContent.NPCType<GoddessOfMemoryBoss>());
            return bossIndex >= 0 && bossIndex < Main.maxNPCs && Main.npc[bossIndex].ai[0] != (float)ActionState.Dying ? Main.npc[bossIndex] : null;
        }

        public override void SetDefaults()
        {
            Projectile.width = 2;
            Projectile.height = 2;
            Projectile.aiStyle = -1;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.hide = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 2 * DropInterval + 1;
        }

        public override void AI()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                return;
            }

            NPC boss = GetActiveBoss();
            if (boss == null)
            {
                Projectile.Kill();
                return;
            }

            int time = (int)Projectile.ai[1]++;
            if (time % DropInterval == 0 && boss.HasValidTarget)
            {
                Vector2 position = Main.player[boss.target].Center - Vector2.UnitY * ScytheOfCausality.FallHeight;
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), position, Vector2.Zero,
                    ModContent.ProjectileType<ScytheOfCausality>(), Projectile.damage, 0f, Main.myPlayer);
            }
        }
    }
}
