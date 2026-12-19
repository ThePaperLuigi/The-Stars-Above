using Microsoft.Xna.Framework;
using StarsAbove.NPCs.GoddessOfMemory;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using static StarsAbove.NPCs.AttackLibrary.AttackLibrary;

namespace StarsAbove.Projectiles.Bosses.GoddessOfMemory
{
    public class GoddessOfMemoryDukeBubbles : ModProjectile
    {
        internal const byte PopPacketId = 6;

        public override void SetDefaults()
        {
            Projectile.width = (int)(48 * 0.7f);
            Projectile.height = (int)(48 * 0.7f);
            Projectile.aiStyle = -1;
            Projectile.hostile = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 120;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                int bossIndex = NPC.FindFirstNPC(ModContent.NPCType<GoddessOfMemoryBoss>());
                if (bossIndex < 0 || bossIndex >= Main.maxNPCs || Main.npc[bossIndex].ai[0] == (float)ActionState.Dying)
                {
                    Projectile.Kill();
                    return;
                }
            }

            Projectile.velocity *= 0.96f;
            Lighting.AddLight(Projectile.Center, Vector3.One);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            if (info.Damage <= 0)
            {
                return;
            }

            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                ModPacket packet = Mod.GetPacket();
                packet.Write(PopPacketId);
                packet.Write(Projectile.identity);
                packet.Send();
            }

            Projectile.Kill();
        }

        internal static void HandlePopRequest(int identity, int playerIndex)
        {
            if (Main.netMode != NetmodeID.Server || playerIndex < 0 || playerIndex >= Main.maxPlayers || !Main.player[playerIndex].active)
            {
                return;
            }

            foreach (Projectile bubble in Main.ActiveProjectiles)
            {
                if (bubble.owner == Main.myPlayer && bubble.identity == identity && bubble.ModProjectile is GoddessOfMemoryDukeBubbles &&
                    Vector2.DistanceSquared(bubble.Center, Main.player[playerIndex].Center) <= 192f * 192f)
                {
                    bubble.Kill();
                    return;
                }
            }
        }

        public override void OnKill(int timeLeft)
        {
            if (Main.dedServ)
            {
                return;
            }

            for (int i = 0; i < 20; i++)
            {
                Dust.NewDust(Projectile.Center, 0, 0, DustID.Water, Main.rand.Next(-7, 7), Main.rand.Next(-7, 7), 150, default, 0.9f);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            AuthorityOfMemoriesEffects.DrawProjectile(Projectile);
            return false;
        }
    }
}
