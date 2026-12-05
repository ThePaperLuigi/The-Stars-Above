using Microsoft.Xna.Framework;
using StarsAbove.Items.Consumables;
using StarsAbove.NPCs.GoddessOfMemory;
using StarsAbove.Subworlds;
using SubworldLibrary;
using System;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using static StarsAbove.NPCs.AttackLibrary.AttackLibrary;

namespace StarsAbove.Systems
{
    public class GoddessOfMemoryArenaSystem : ModSystem
    {
        internal const byte EntrancePacketId = 5;
        internal const int FocusTicks = 45;
        internal const int FireworkTicks = 120;
        internal const int ReleaseTicks = 30;
        internal const int CameraReleaseTick = SpawnTick + 1;
        internal const int FinalArena = 5;
        private const int FinalArenaFloorOffset = 35;
        private const int FinalArenaBossClearance = 192;
        private const int SpawnTick = FocusTicks + FireworkTicks;
        private const int EntranceTicks = CameraReleaseTick + ReleaseTicks;
        private const int WipeExitDelay = 3 * 60;
        private const int WipeExitRetryDelay = 60;
        private static ulong? wipeExitTick;

        private enum Message : byte
        {
            Entrance = 1,
            RequestSummon,
            Voice,
            WipeExit
        }

        internal static Vector2 FocusPosition { get; private set; }
        internal static int ElapsedTicks { get; private set; } = -1;
        internal static bool HasSpawned { get; private set; }
        internal static bool IsWipeExitPending { get; private set; }

        public static bool IsActive => SubworldSystem.IsActive<GoddessOfMemorySubworld>();
        public static bool ActiveIsPhase { get; private set; }
        public static int ActiveArena { get; private set; } = 1;
        internal static bool IsFinalArena => IsActive && ActiveIsPhase && ActiveArena == FinalArena;
        public static Vector2 ActiveCenter => GetArenaCenter(ActiveIsPhase, ActiveArena);
        private static Vector2 ActiveSpawnCenter => IsFinalArena ? ActiveCenter + new Vector2(0f, FinalArenaFloorOffset * 16f) : ActiveCenter;
        internal static float FinalArenaReflectionY => GetArenaCenter(true, FinalArena).Y + FinalArenaFloorOffset * 16f - 8f;

        internal static Vector2 GetBossSpawnCenter()
        {
            return GetBossSpawnCenter(ActiveCenter, GoddessOfMemoryBoss.HitboxSize, GoddessOfMemoryBoss.HitboxSize);
        }

        private static Vector2 GetBossSpawnCenter(Vector2 center, int width, int height)
        {
            if (IsFinalArena)
            {
                center.Y = FinalArenaReflectionY - FinalArenaBossClearance - height / 2f;
            }

            return FindLandingCenter(center, width, height);
        }

        internal static ReadOnlySpan<int> GetArenaIds(bool isPhase) => isPhase ? [1, 2, 3, 4] : [1, 3, 4, 5, 6];

        public static Vector2 GetArenaCenter(bool isPhase, int arena)
        {
            if (isPhase && arena == FinalArena)
            {
                return new Vector2(Main.maxTilesX / 2 * 16f + 8f, (Main.maxTilesY - 135) * 16f + 8f);
            }

            if (!GetArenaIds(isPhase).Contains(arena))
            {
                throw new ArgumentOutOfRangeException(nameof(arena));
            }

            int centerX = Main.maxTilesX / 2;
            int centerY = Main.maxTilesY / 2;
            if (isPhase || arena > 1)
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

            boss.Center = GetBossSpawnCenter(center, boss.width, boss.height);
            boss.velocity = Vector2.Zero;
            boss.netUpdate = true;
        }

        public static void TeleportPlayerToArena(Player player)
        {
            if (!IsActive || !player.active || Main.netMode == NetmodeID.MultiplayerClient)
            {
                return;
            }

            Vector2 position = FindLandingCenter(ActiveSpawnCenter, player.width, player.height) - player.Size / 2f;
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

            bool midnight = ActiveIsPhase ? ActiveArena == 1 || ActiveArena == 4 || ActiveArena == FinalArena : ActiveArena == 5;
            bool dusk = ActiveIsPhase ? ActiveArena == 2 : ActiveArena == 4 || ActiveArena == 6;
            bool morning = !ActiveIsPhase && ActiveArena == 3;
            Main.dayTime = !midnight;
            Main.time = midnight ? 16200 : dusk ? Main.dayLength - 1800 : morning ? 5400 : 27000;//Is there a better way of doing this?
        }

        private static void UpdateSpawnPoint()
        {
            Point center = ActiveSpawnCenter.ToTileCoordinates();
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
            ResetEncounter();
        }

        public override void OnWorldUnload()
        {
            ActiveIsPhase = false;
            ActiveArena = 1;
            ResetEncounter();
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
            writer.Write(IsWipeExitPending);
        }

        public override void NetReceive(BinaryReader reader)
        {
            ActiveIsPhase = reader.ReadBoolean();
            ReadOnlySpan<int> arenas = GetArenaIds(ActiveIsPhase);
            int arena = reader.ReadByte();
            int regularArena = Math.Clamp(arena, arenas[0], arenas[^1]);
            ActiveArena = ActiveIsPhase && arena == FinalArena ? FinalArena : arenas.Contains(regularArena) ? regularArena : arenas[0];
            IsWipeExitPending = reader.ReadBoolean();
            if (IsActive)
            {
                UpdateSpawnPoint();
                ApplyArenaTime();
            }
        }

        private static void ResetEncounter()
        {
            FocusPosition = Vector2.Zero;
            ElapsedTicks = -1;
            HasSpawned = false;
            IsWipeExitPending = false;
            wipeExitTick = null;
        }

        private static ModPacket CreateArenaPacket(Message message)
        {
            ModPacket packet = StarsAbove.Instance.GetPacket();
            packet.Write(EntrancePacketId);
            packet.Write((byte)message);
            return packet;
        }

        internal static void RequestSummon()
        {
            CreateArenaPacket(Message.RequestSummon).Send();
        }

        internal static void PlayVoice(GoddessOfMemoryVoice voice)
        {
            if (!IsActive || Main.netMode == NetmodeID.MultiplayerClient)
            {
                return;
            }

            ReadOnlySpan<SoundStyle> variants = StarsAboveAudio.GetGoddessOfMemoryVoiceVariants(voice);
            if (variants.IsEmpty)
            {
                return;
            }

            int variant = Main.rand.Next(variants.Length);
            if (Main.netMode == NetmodeID.Server)
            {
                ModPacket packet = CreateArenaPacket(Message.Voice);
                packet.Write((byte)voice);
                packet.Write((byte)variant);
                packet.Send();
            }
            else
            {
                PlayVoiceLocally(variants[variant]);
            }
        }

        internal static void PlayVoiceLocally(SoundStyle voice)
        {
            if (Main.dedServ || disableBossVoiceLines)
            {
                return;
            }

            ulong endTick = Main.GameUpdateCount + 7UL * 60;
            SoundEngine.PlaySound(voice, updateCallback: _ => Main.GameUpdateCount < endTick);
        }

        internal static void BeginWipeExit()
        {
            if (!IsActive || Main.netMode == NetmodeID.MultiplayerClient || IsWipeExitPending)
            {
                return;
            }

            IsWipeExitPending = true;
            wipeExitTick = Main.GameUpdateCount + WipeExitDelay;
            SynchronizeArena();
            PlayVoice(GoddessOfMemoryVoice.IWillRememberYou);
        }

        public override void PostUpdateEverything()
        {//In singleplayer, autospawn the boss. Multiplayer needs to use the boss item again (Remember to write that in the description)
            if (!IsActive || Main.gameMenu)
            {
                return;
            }

            if (IsWipeExitPending)
            {
                if (wipeExitTick is ulong exitTick && Main.GameUpdateCount >= exitTick)
                {
                    if (Main.netMode == NetmodeID.Server)
                    {
                        CreateArenaPacket(Message.WipeExit).Send();
                        wipeExitTick = Main.GameUpdateCount + WipeExitRetryDelay;
                    }
                    else
                    {
                        wipeExitTick = null;
                        SubworldSystem.Exit();
                    }
                }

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

            if (ElapsedTicks == SpawnTick)
            {
                if (Main.netMode != NetmodeID.MultiplayerClient && !IsIntroCutscenePlaying())
                {
                    ElapsedTicks = CameraReleaseTick;
                    SendEntrance();
                }

                return;
            }

            if (ElapsedTicks == CameraReleaseTick && Main.netMode == NetmodeID.MultiplayerClient && IsIntroCutscenePlaying())
            {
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

        private static bool IsIntroCutscenePlaying()
        {
            int bossIndex = NPC.FindFirstNPC(ModContent.NPCType<GoddessOfMemoryBoss>());
            return bossIndex >= 0 && Main.npc[bossIndex].ModNPC is GoddessOfMemoryBoss { IntroCutsceneTicksRemaining: > 0 };
        }

        private void StartEntrance()
        {
            FocusPosition = GetBossSpawnCenter();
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

            ModPacket packet = CreateArenaPacket(Message.Entrance);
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
                    int elapsed = reader.ReadInt16();
                    Vector2 focusPosition = new Vector2(reader.ReadSingle(), reader.ReadSingle());
                    if (elapsed != CameraReleaseTick || ElapsedTicks >= 0)
                    {
                        ElapsedTicks = elapsed;
                        FocusPosition = focusPosition;
                    }
                    break;
                case Message.RequestSummon when Main.netMode == NetmodeID.Server && fromClient:
                    Player player = Main.player[whoAmI];
                    if (!IsWipeExitPending && ElapsedTicks < 0 && player.active && !player.dead && !player.ghost &&
                        player.HasItem(ModContent.ItemType<GoddessOfMemorySubworldTestItem>()) &&
                        !NPC.AnyNPCs(ModContent.NPCType<GoddessOfMemoryBoss>()))
                    {
                        StartEntrance();
                    }
                    break;
                case Message.Voice when Main.netMode == NetmodeID.MultiplayerClient:
                    ReadOnlySpan<SoundStyle> variants = StarsAboveAudio.GetGoddessOfMemoryVoiceVariants((GoddessOfMemoryVoice)reader.ReadByte());
                    int variant = reader.ReadByte();
                    if ((uint)variant < (uint)variants.Length)
                    {
                        PlayVoiceLocally(variants[variant]);
                    }
                    break;
                case Message.WipeExit when Main.netMode == NetmodeID.MultiplayerClient:
                    SubworldSystem.Exit();
                    break;
            }
        }
    }
}
