using Microsoft.Xna.Framework;
using StarsAbove.NPCs.Arbitration;
using StarsAbove.Subworlds;
using SubworldLibrary;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace StarsAbove.Systems
{
    public class ArbitrationArenaSystem : ModSystem
    {
        private bool hasSpawned;

        internal static Vector2 GetBossSpawnCenter()
        {
            return new Vector2(14676, 5129);
        }

        public override void OnWorldLoad()
        {
            hasSpawned = false;
        }

        public override void OnWorldUnload()
        {
            hasSpawned = false;
        }

        public override void PostUpdateEverything()
        {
            if (Main.netMode != NetmodeID.SinglePlayer || hasSpawned || Main.gameMenu || !SubworldSystem.IsActive<Katabasis>())
            {
                return;
            }

            Player target = Main.LocalPlayer;
            if (!target.active || target.dead || target.ghost)
            {
                return;
            }

            int bossType = ModContent.NPCType<ArbitrationBoss>();
            hasSpawned = NPC.AnyNPCs(bossType);
            if (!hasSpawned)
            {
                Vector2 center = GetBossSpawnCenter();
                int npcIndex = NPC.NewNPC(new EntitySource_BossSpawn(target), (int)center.X,
                    (int)center.Y + 150 / 2, bossType, Target: target.whoAmI);
                hasSpawned = npcIndex >= 0 && npcIndex < Main.maxNPCs;
            }
        }
    }
}
