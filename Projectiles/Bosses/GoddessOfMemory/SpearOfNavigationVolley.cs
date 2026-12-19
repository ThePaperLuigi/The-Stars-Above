using Microsoft.Xna.Framework;
using StarsAbove.NPCs.GoddessOfMemory;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using static StarsAbove.NPCs.AttackLibrary.AttackLibrary;

namespace StarsAbove.Projectiles.Bosses.GoddessOfMemory
{
    public class SpearOfNavigationVolley : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = 2;
            Projectile.height = 2;
            Projectile.hide = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 480;
        }

        public override void AI()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                return;
            }

            int bossIndex = NPC.FindFirstNPC(ModContent.NPCType<GoddessOfMemoryBoss>());
            if (bossIndex < 0 || bossIndex >= Main.maxNPCs || Main.npc[bossIndex].ai[0] == (float)ActionState.Dying)
            {
                Projectile.Kill();
                return;
            }

            NPC boss = Main.npc[bossIndex];
            int time = (int)Projectile.ai[1]++;
            if (time % 60 == 0 && boss.HasValidTarget)
            {
                Vector2 position = boss.Center - Vector2.UnitY * SpearOfNavigationThrown.WindupHeight;
                float launchAngle = (Main.player[boss.target].Center - position).SafeNormalize(Vector2.UnitY).ToRotation();
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), position, Vector2.Zero,
                    ModContent.ProjectileType<SpearOfNavigationThrown>(), Projectile.damage, 0f, Main.myPlayer, 0f, launchAngle);
            }
        }
    }
}
