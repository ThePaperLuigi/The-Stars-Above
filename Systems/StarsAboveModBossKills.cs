using SubworldLibrary;
using System;
using System.IO;
using Terraria;
using Terraria.ID;
using Terraria.IO;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace StarsAbove.Systems
{
    public class DownedBossSystem : ModSystem, ICopyWorldData
    {
        [Flags]
        internal enum SubworldBoss : byte
        {
            Arbitration = 1,
            Tsukiyomi = 2,
            GoddessOfMemory = 4
        }

        internal const byte SubworldBossDefeatedPacket = 4;
        private const string SubworldBossDefeatsKey = "StarsAbove:SubworldBossDefeats";

        private static WorldFileData subworldMainWorld;
        private static SubworldBoss pendingSubworldDefeats;

        public static bool downedWarrior = false;
        public static bool downedVagrant = false;
        public static bool downedPenth = false;
        public static bool downedArbiter = false;
        public static bool downedNalhaun = false;
        public static bool downedTsuki = false;
        public static bool downedDioskouroi = false;
        public static bool downedThespian = false;
        public static bool downedStarfarers = false;
        public static bool downedGoddessOfMemory = false;

        private static SubworldBoss SubworldDefeats =>
            (downedArbiter ? SubworldBoss.Arbitration : 0) |
            (downedTsuki ? SubworldBoss.Tsukiyomi : 0) |
            (downedGoddessOfMemory ? SubworldBoss.GoddessOfMemory : 0);

        public override void ClearWorld()
        {
            downedWarrior = false;
            downedVagrant = false;
            downedPenth = false;
            downedArbiter = false;
            downedNalhaun = false;
            downedTsuki = false;
            downedDioskouroi = false;
            downedThespian = false;
            downedStarfarers = false;
            downedGoddessOfMemory = false;
        }

        public override void OnWorldLoad()
        {
            if (SubworldSystem.Current != null || subworldMainWorld == null)
            {
                return;
            }

            if (Main.netMode == NetmodeID.SinglePlayer && Main.ActiveWorldFileData == subworldMainWorld)
            {
                MergeSubworldBossDefeats(pendingSubworldDefeats);
            }
            else
            {
                subworldMainWorld = null;
                pendingSubworldDefeats = 0;
            }
        }

        public override void OnWorldUnload()
        {
            ClearWorld();
        }

        public void CopyMainWorldData()
        {
            if (SubworldSystem.Current != null)
            {
                return;
            }

            if (Main.netMode == NetmodeID.SinglePlayer)
            {
                subworldMainWorld = Main.ActiveWorldFileData;
                pendingSubworldDefeats = 0;
            }

            SubworldSystem.CopyWorldData(SubworldBossDefeatsKey, (byte)SubworldDefeats);
        }

        public void ReadCopiedMainWorldData()
        {
            SubworldBoss defeats = (SubworldBoss)SubworldSystem.ReadCopiedWorldData<byte>(SubworldBossDefeatsKey);
            MergeSubworldBossDefeats(defeats | pendingSubworldDefeats);
        }

        internal static void RecordSubworldBossDefeat(SubworldBoss boss)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                return;
            }

            if ((SubworldDefeats & boss) == boss)
            {
                return;
            }

            if (SubworldSystem.Current != null)
            {
                if (Main.netMode == NetmodeID.Server)
                {
                    SubworldSystem.SendToMainServer(StarsAbove.Instance, new byte[] { SubworldBossDefeatedPacket, (byte)boss });
                }
                else
                {
                    pendingSubworldDefeats |= boss;
                }
            }

            ApplySubworldBossDefeatsAndSync(boss);
        }

        internal static void ApplySubworldBossDefeatsAndSync(SubworldBoss defeats)
        {
            SubworldBoss previousDefeats = SubworldDefeats;
            MergeSubworldBossDefeats(defeats);
            if (Main.netMode == NetmodeID.Server && previousDefeats != SubworldDefeats)
            {
                NetMessage.SendData(MessageID.WorldData);
            }
        }

        private static void MergeSubworldBossDefeats(SubworldBoss defeats)
        {
            downedArbiter |= (defeats & SubworldBoss.Arbitration) != 0;
            downedTsuki |= (defeats & SubworldBoss.Tsukiyomi) != 0;
            downedGoddessOfMemory |= (defeats & SubworldBoss.GoddessOfMemory) != 0;
        }

        public override void SaveWorldData(TagCompound tag)
        {
            if (downedWarrior)
            {
                tag["downedWarrior"] = true;
            }
            if (downedVagrant)
            {
                tag["downedVagrant"] = true;
            }
            if (downedNalhaun)
            {
                tag["downedNalhaun"] = true;
            }
            if (downedPenth)
            {
                tag["downedPenth"] = true;
            }
            if (downedArbiter)
            {
                tag["downedArbiter"] = true;
            }
            if (downedTsuki)
            {
                tag["downedTsuki"] = true;
            }
            if (downedDioskouroi)
            {
                tag["downedDioskouroi"] = true;
            }
            if (downedThespian)
            {
                tag["downedThespian"] = true;
            }
            if (downedStarfarers)
            {
                tag["downedStarfarers"] = true;
            }
            if (downedGoddessOfMemory)
            {
                tag[nameof(downedGoddessOfMemory)] = true;
            }
            // if (downedOtherBoss) {
            //	tag["downedOtherBoss"] = true;
            // }
        }

        public override void LoadWorldData(TagCompound tag)
        {
            downedWarrior = tag.ContainsKey("downedWarrior");
            downedVagrant = tag.ContainsKey("downedVagrant");
            downedNalhaun = tag.ContainsKey("downedNalhaun");
            downedPenth = tag.ContainsKey("downedPenth");
            downedArbiter |= tag.ContainsKey("downedArbiter");
            downedTsuki |= tag.ContainsKey("downedTsuki");
            downedDioskouroi = tag.ContainsKey("downedDioskouroi");
            downedThespian = tag.ContainsKey("downedThespian");
            downedStarfarers = tag.ContainsKey("downedStarfarers");
            downedGoddessOfMemory |= tag.ContainsKey(nameof(downedGoddessOfMemory));

        }

        public override void NetSend(BinaryWriter writer)
        {
            //Order of operations is important and has to match that of NetReceive
            var flags = new BitsByte();
            flags[0] = downedWarrior;
            flags[1] = downedVagrant;
            flags[2] = downedNalhaun;
            flags[3] = downedPenth;
            flags[4] = downedArbiter;
            flags[5] = downedTsuki;
            flags[6] = downedDioskouroi;
            flags[7] = downedThespian;
            writer.Write(flags);

            var remainingFlags = new BitsByte();
            remainingFlags[0] = downedStarfarers;
            remainingFlags[1] = downedGoddessOfMemory;
            writer.Write(remainingFlags);
        }

        public override void NetReceive(BinaryReader reader)
        {

            BitsByte flags = reader.ReadByte();
            downedWarrior = flags[0];
            downedVagrant = flags[1];
            downedNalhaun = flags[2];
            downedPenth = flags[3];
            downedArbiter = flags[4];
            downedTsuki = flags[5];
            downedDioskouroi = flags[6];
            downedThespian = flags[7];

            BitsByte remainingFlags = reader.ReadByte();
            downedStarfarers = remainingFlags[0];
            downedGoddessOfMemory = remainingFlags[1];
        }
    }
}

