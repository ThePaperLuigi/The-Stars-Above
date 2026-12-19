using Microsoft.Xna.Framework;
using StarsAbove.Buffs.GoddessOfMemory;
using StarsAbove.NPCs.GoddessOfMemory;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace StarsAbove.Systems
{
    public class GoddessOfMemoryPlayer : ModPlayer
    {
        private bool pendingRespawn;

        public override void OnRespawn()
        {
            bool multiplayerBossActive = Main.netMode != NetmodeID.SinglePlayer && NPC.AnyNPCs(ModContent.NPCType<GoddessOfMemoryBoss>());
            pendingRespawn = Main.netMode != NetmodeID.MultiplayerClient && (multiplayerBossActive || GoddessOfMemoryArenaSystem.IsActive);
            if (pendingRespawn)
            {
                GoddessOfMemoryPlayerSystem.hasPendingRespawns = true;
            }
            if (multiplayerBossActive)
            {
                Player.AddBuff(ModContent.BuffType<Buffs.Invincibility>(), 5 * 60);
            }
        }

        internal void CompleteRespawn()
        {
            if (!pendingRespawn)
            {
                return;
            }

            pendingRespawn = false;
            if (!Player.active || Player.dead)
            {
                return;
            }

            if (Main.netMode == NetmodeID.Server)
            {
                int bossIndex = NPC.FindFirstNPC(ModContent.NPCType<GoddessOfMemoryBoss>());
                if (bossIndex >= 0 && bossIndex < Main.maxNPCs)
                {
                    NPC boss = Main.npc[bossIndex];
                    Vector2 spawnCenter = boss.Center;
                    float closestDistance = float.MaxValue;
                    for (int i = 0; i < Main.maxPlayers; i++)
                    {
                        Player teammate = Main.player[i];
                        if (!teammate.active || teammate.dead || teammate.ghost || teammate.whoAmI == Player.whoAmI ||
                            !teammate.TryGetModPlayer(out GoddessOfMemoryPlayer teammateState) || teammateState.pendingRespawn)
                        {
                            continue;
                        }

                        if (teammate.whoAmI == boss.target)
                        {
                            spawnCenter = teammate.Center;
                            break;
                        }

                        float distance = Vector2.DistanceSquared(teammate.Center, boss.Center);
                        if (distance < closestDistance)
                        {
                            spawnCenter = teammate.Center;
                            closestDistance = distance;
                        }
                    }

                    GoddessOfMemoryArenaSystem.TeleportPlayer(Player, spawnCenter - Player.Size / 2f);
                    return;
                }
            }

            if (GoddessOfMemoryArenaSystem.IsActive)
            {
                GoddessOfMemoryArenaSystem.TeleportPlayerToArena(Player);
            }
        }

        public override void Kill(double damage, int hitDirection, bool pvp, PlayerDeathReason damageSource)
        {
            if (!GoddessOfMemoryArenaSystem.IsActive)
            {
                return;
            }

            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                int bossIndex = NPC.FindFirstNPC(ModContent.NPCType<GoddessOfMemoryBoss>());
                if (bossIndex >= 0 && bossIndex < Main.maxNPCs && Main.npc[bossIndex].ModNPC is GoddessOfMemoryBoss boss)
                {
                    boss.CheckForPartyWipe();
                }
            }

            if (Main.netMode != NetmodeID.SinglePlayer)
            {
                Player.respawnTimer = 0;
            }
        }

        public override void UpdateDead()
        {
            if (GoddessOfMemoryArenaSystem.IsActive && Main.netMode != NetmodeID.SinglePlayer)
            {
                Player.respawnTimer = 0;
            }
        }

        public override void PreUpdateBuffs()
        {
            if (!GoddessOfMemoryArenaSystem.IsActive)
            {
                return;
            }

            int arenaBuff = GoddessOfMemoryArenaSystem.ActiveIsPhase
                ? GoddessOfMemoryArenaSystem.ActiveArena switch
                {
                    1 => ModContent.BuffType<GoddessOfMemoryPhase1Buff>(),
                    2 => ModContent.BuffType<GoddessOfMemoryPhase2Buff>(),
                    3 => ModContent.BuffType<GoddessOfMemoryPhase3Buff>(),
                    4 => ModContent.BuffType<GoddessOfMemoryPhase4Buff>(),
                    GoddessOfMemoryArenaSystem.FinalArena => ModContent.BuffType<GoddessOfMemoryFinalPhaseBuff>(),
                    _ => 0
                }
                : GoddessOfMemoryArenaSystem.ActiveArena == 1 ? ModContent.BuffType<MoiraesReflection>() : 0;

            for (int i = Player.buffType.Length - 1; i >= 0; i--)
            {
                int buffType = Player.buffType[i];
                if (buffType != arenaBuff && (buffType == ModContent.BuffType<MoiraesReflection>()
                    || buffType == ModContent.BuffType<GoddessOfMemoryPhase1Buff>()
                    || buffType == ModContent.BuffType<GoddessOfMemoryPhase2Buff>()
                    || buffType == ModContent.BuffType<GoddessOfMemoryPhase3Buff>()
                    || buffType == ModContent.BuffType<GoddessOfMemoryPhase4Buff>()
                    || buffType == ModContent.BuffType<GoddessOfMemoryFinalPhaseBuff>()))
                {
                    Player.DelBuff(i);
                }
            }

            if (arenaBuff != 0)
            {
                Player.AddBuff(arenaBuff, 2, quiet: true);
            }
        }

        public override void PostUpdateEquips()
        {
            if (Player.HasBuff<CelestialAugury>())
            {
                Player.wingTime = Player.wingTimeMax;
                Player.rocketTime = Player.rocketTimeMax;
            }
        }
    }

    public class GoddessOfMemoryPlayerSystem : ModSystem
    {
        internal static bool hasPendingRespawns;

        public override void PostUpdatePlayers()
        {
            if (!hasPendingRespawns)
            {
                return;
            }

            hasPendingRespawns = false;
            for (int i = 0; i < Main.maxPlayers; i++)
            {
                Player player = Main.player[i];
                if (player.active && player.TryGetModPlayer(out GoddessOfMemoryPlayer respawningPlayer))
                {
                    respawningPlayer.CompleteRespawn();
                }
            }
        }
    }
}
