using Microsoft.Xna.Framework;
using StarsAbove.Items.Consumables;
using StarsAbove.NPCs.GoddessOfMemory;
using StarsAbove.Subworlds;
using SubworldLibrary;
using System;
using System.IO;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace StarsAbove.Systems
{
    public class GoddessOfMemoryArenaSystem : ModSystem
    {
        internal const byte EntrancePacketId = 5;
        internal const int FocusTicks = 45;
        internal const int FireworkTicks = 120;
        internal const int ReleaseTicks = 30;
        private const int SpawnTick = FocusTicks + FireworkTicks;
        private const int EntranceTicks = SpawnTick + ReleaseTicks;

        private enum Message : byte
        {
            Entrance = 1,
            RequestSummon
        }

        internal static Vector2 FocusPosition { get; private set; }
        internal static int ElapsedTicks { get; private set; } = -1;
        internal static bool HasSpawned { get; private set; }

        public static bool IsActive => SubworldSystem.IsActive<GoddessOfMemorySubworld>();
        public static bool ActiveIsPhase { get; private set; }
        public static int ActiveArena { get; private set; } = 1;
        public static Vector2 ActiveCenter => GetArenaCenter(ActiveIsPhase, ActiveArena);

        private static Vector2 GetInitialBossCenter()
        {
            return FindLandingCenter(GetArenaCenter(false, 1), GoddessOfMemoryBoss.HitboxSize, GoddessOfMemoryBoss.HitboxSize);
        }

        public static Vector2 GetArenaCenter(bool isPhase, int arena)
        {
            int maximum = isPhase ? 4 : 6;
            if (arena < 1 || arena > maximum)
            {
                throw new ArgumentOutOfRangeException(nameof(arena));
            }

            int centerX = Main.maxTilesX / 2;
            int centerY = Main.maxTilesY / 2;
            if (isPhase || arena > 2)
            {
                centerY += 50;
            }

            if (isPhase)
            {
                centerX += (arena * 2 - 5) * 600;
            }
            else
            {
                switch (arena)
                {
                    case 2:
                        centerY = Main.maxTilesY - 131;//Maybe should not hardcode for other layers?
                        break;
                    case 3:
                        centerX -= 2400;
                        break;
                    case 4:
                        centerX -= 1200;
                        break;
                    case 5:
                        centerX += 1200;
                        break;
                    case 6:
                        centerX += 2400;
                        break;
                }
            }

            return new Vector2(centerX * 16f + 8f, centerY * 16f + 8f);
        }

        public static void ResetArena()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                return;
            }

            ActiveIsPhase = false;
            ActiveArena = 1;
            UpdateSpawnPoint();
            ApplyArenaTime();
            SynchronizeArena();
        }

        public static void ChangeArena(NPC boss, bool isPhase, int arena)
        {
            if (!IsActive || Main.netMode == NetmodeID.MultiplayerClient)
            {
                return;
            }

            Vector2 center = GetArenaCenter(isPhase, arena);
            ActiveIsPhase = isPhase;
            ActiveArena = arena;
            UpdateSpawnPoint();
            ApplyArenaTime();
            SynchronizeArena();
            //Teleport everonye to the arena
            for (int i = 0; i < Main.maxPlayers; i++)
            {
                Player player = Main.player[i];
                if (player.active)
                {
                    TeleportPlayerToArena(player);
                }
            }

            boss.Center = FindLandingCenter(center, boss.width, boss.height);
            boss.velocity = Vector2.Zero;
            boss.netUpdate = true;
        }

        public static void TeleportPlayerToArena(Player player)
        {
            if (!IsActive || !player.active || Main.netMode == NetmodeID.MultiplayerClient)
            {
                return;
            }

            Vector2 position = FindLandingCenter(ActiveCenter, player.width, player.height) - player.Size / 2f;
            if (Main.netMode == NetmodeID.Server)
            {
                RemoteClient.CheckSection(player.whoAmI, position);
            }
            //Remove anything that might mess up the teleport. May add this to other boss teleports, but lazy
            player.RemoveAllGrapplingHooks();
            player.Teleport(position, TeleportationStyleID.RodOfDiscord);
            player.velocity = Vector2.Zero;
            player.fallStart = (int)(player.position.Y / 16f);
            player.fallStart2 = player.fallStart;

            if (Main.netMode != NetmodeID.SinglePlayer)
            {
                NetMessage.SendData(MessageID.TeleportEntity, number: 0, number2: player.whoAmI, number3: position.X, number4: position.Y, number5: TeleportationStyleID.RodOfDiscord);
            }
        }

        private static Vector2 FindLandingCenter(Vector2 center, int width, int height)
        {
            int maximumOffset = Math.Max(0, 49 * 16 - height / 2);
            for (int offset = 0; offset <= maximumOffset; offset++)
            {
                Vector2 position = center - new Vector2(width / 2f, height / 2f + offset);
                if (!Collision.SolidCollision(position, width, height))
                {
                    return center - new Vector2(0f, offset);
                }
            }

            return center;
        }

        public static void ApplyArenaTime()
        {
            if (!IsActive)
            {
                return;
            }

            bool midnight = ActiveIsPhase ? ActiveArena == 1 || ActiveArena == 4 : ActiveArena == 5;
            bool dusk = ActiveIsPhase ? ActiveArena == 2 : ActiveArena == 4 || ActiveArena == 6;
            bool morning = !ActiveIsPhase && ActiveArena == 3;
            Main.dayTime = !midnight;
            Main.time = midnight ? 16200 : dusk ? Main.dayLength - 1800 : morning ? 5400 : 27000;//Is there a better way of doing this?
        }

        private static void UpdateSpawnPoint()
        {
            Point center = ActiveCenter.ToTileCoordinates();
            Main.spawnTileX = center.X;
            Main.spawnTileY = center.Y;
        }

        private static void SynchronizeArena()
        {
            if (IsActive && Main.netMode == NetmodeID.Server && !WorldGen.generatingWorld)
            {
                NetMessage.SendData(MessageID.WorldData);
            }
        }

        public override void OnWorldLoad()
        {
            ActiveIsPhase = false;
            ActiveArena = 1;
            ResetEntrance();
        }

        public override void OnWorldUnload()
        {
            ActiveIsPhase = false;
            ActiveArena = 1;
            ResetEntrance();
        }

        public override void PreUpdateTime()
        {
            ApplyArenaTime();
        }

        public override void ModifyTimeRate(ref double timeRate, ref double tileUpdateRate, ref double eventUpdateRate)
        {
            if (IsActive)
            {
                timeRate = 0;
            }
        }

        public override void NetSend(BinaryWriter writer)
        {
            writer.Write(ActiveIsPhase);
            writer.Write((byte)ActiveArena);
        }

        public override void NetReceive(BinaryReader reader)
        {
            ActiveIsPhase = reader.ReadBoolean();
            ActiveArena = Math.Clamp((int)reader.ReadByte(), 1, ActiveIsPhase ? 4 : 6);
            if (IsActive)
            {
                UpdateSpawnPoint();
                ApplyArenaTime();
            }
        }

        private void ResetEntrance()
        {
            FocusPosition = Vector2.Zero;
            ElapsedTicks = -1;
            HasSpawned = false;
        }

        internal static void RequestSummon()
        {
            ModPacket packet = StarsAbove.Instance.GetPacket();
            packet.Write(EntrancePacketId);
            packet.Write((byte)Message.RequestSummon);
            packet.Send();
        }

        public override void PostUpdateEverything()
        {//In singleplayer, autospawn the boss. Multiplayer needs to use the boss item again (Remember to write that in the description)
            if (!IsActive || Main.gameMenu)
            {
                return;
            }

            if (ElapsedTicks < 0)
            {
                if (Main.netMode == NetmodeID.SinglePlayer && !HasSpawned && !Main.LocalPlayer.dead && !Main.LocalPlayer.ghost)
                {
                    HasSpawned = NPC.AnyNPCs(ModContent.NPCType<GoddessOfMemoryBoss>());
                    if (!HasSpawned)
                    {
                        StartEntrance();
                    }
                }

                return;
            }

            if (++ElapsedTicks >= EntranceTicks)
            {
                ElapsedTicks = -1;
            }
            else if (ElapsedTicks == SpawnTick && Main.netMode != NetmodeID.MultiplayerClient)
            {
                SpawnBoss();
            }
        }

        private void StartEntrance()
        {
            FocusPosition = GetInitialBossCenter();
            ElapsedTicks = 0;
            SendEntrance();
        }

        private void SpawnBoss()
        {
            int bossType = ModContent.NPCType<GoddessOfMemoryBoss>();
            HasSpawned = NPC.AnyNPCs(bossType);
            if (!HasSpawned)
            {
                Player target = FindSpawnTarget();
                if (target != null)
                {
                    int npcIndex = NPC.NewNPC(new EntitySource_BossSpawn(target), (int)FocusPosition.X,
                        (int)FocusPosition.Y + GoddessOfMemoryBoss.HitboxSize / 2, bossType, Target: target.whoAmI);
                    HasSpawned = npcIndex < Main.maxNPCs;
                    if (HasSpawned && Main.netMode == NetmodeID.Server)
                    {
                        NetMessage.SendData(MessageID.SyncNPC, number: npcIndex);
                    }
                }
            }

            SendEntrance();
        }

        private static Player FindSpawnTarget()
        {
            Player target = null;
            float closestDistance = float.MaxValue;
            for (int i = 0; i < Main.maxPlayers; i++)
            {
                Player player = Main.player[i];
                if (!player.active || player.dead || player.ghost)
                {
                    continue;
                }

                float distance = Vector2.DistanceSquared(player.Center, FocusPosition);
                if (distance < closestDistance)
                {
                    target = player;
                    closestDistance = distance;
                }
            }

            return target;
        }

        private void SendEntrance()
        {
            if (Main.netMode != NetmodeID.Server)
            {
                return;
            }

            ModPacket packet = Mod.GetPacket();
            packet.Write(EntrancePacketId);
            packet.Write((byte)Message.Entrance);
            packet.Write((short)ElapsedTicks);
            packet.Write(FocusPosition.X);
            packet.Write(FocusPosition.Y);
            packet.Send();
        }

        internal void HandleEntrancePacket(BinaryReader reader, int whoAmI)
        {
            if (!IsActive)
            {
                return;
            }
            //With help from other mods on github. I hate working with Terraria packets (Thank you unity for having multiplayer assets I can buy)
            bool fromClient = (uint)whoAmI < Main.maxPlayers;
            switch ((Message)reader.ReadByte())
            {
                case Message.Entrance when Main.netMode == NetmodeID.MultiplayerClient:
                    ElapsedTicks = reader.ReadInt16();
                    FocusPosition = new Vector2(reader.ReadSingle(), reader.ReadSingle());
                    break;
                case Message.RequestSummon when Main.netMode == NetmodeID.Server && fromClient:
                    Player player = Main.player[whoAmI];
                    if (ElapsedTicks < 0 && player.active && !player.dead && !player.ghost &&
                        player.HasItem(ModContent.ItemType<GoddessOfMemorySubworldTestItem>()) &&
                        !NPC.AnyNPCs(ModContent.NPCType<GoddessOfMemoryBoss>()))
                    {
                        StartEntrance();
                    }
                    break;
            }
        }
    }
}
