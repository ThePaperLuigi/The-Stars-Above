using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StarsAbove.Buffs.GoddessOfMemory;
using StarsAbove.Projectiles.Bosses.GoddessOfMemory;
using StarsAbove.Systems;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using static StarsAbove.NPCs.AttackLibrary.AttackLibrary;

namespace StarsAbove.NPCs.GoddessOfMemory
{
    [AutoloadBossHead]
    public class GoddessOfMemoryBoss : ModNPC
    {
        private readonly List<int> remainingPhases = new List<int>();
        private readonly List<int> remainingIntermissions = new List<int>();
        private readonly Dictionary<int, HashSet<int>> hammerHitPlayers = new Dictionary<int, HashSet<int>>();
        private int lastPhase;
        private int lastIntermission;
        private int phaseCombatTimer;
        private bool wasCasting;
        private bool playedPhase2TransitionOath;
        private bool phaseTwoMusicStarted;
        private bool checkedPostBattleReward;

        internal const int CutsceneFadeDuration = 30;
        internal const int IntroCutsceneDuration = 230;
        internal const int Phase2TransitionVideoDuration = 600;
        internal const int Phase2TransitionCutsceneDuration = Phase2TransitionVideoDuration + CutsceneFadeDuration;
        private const int Phase2TransitionOathTime = 5 * 60;
        internal int IntroCutsceneTimeLeft { get; private set; }
        internal int Phase2TransitionCutsceneTimeLeft { get; private set; }
        private bool IsHiddenBeforeIntro => IntroCutsceneTimeLeft > IntroCutsceneDuration - CutsceneFadeDuration;

        public const int IdleFrameDuration = 10;
        public int AttackTimer = 120;
        public bool SuppressCastSprite;
        internal bool KeepCastSprite;
        public bool IsSpearCharging;
        public Vector2 SpearChargeDestination;
        internal Vector2 Phase2MoveDestination;
        internal float SkullSpawnX;
        public int CandleOfPromiseSide;
        public readonly List<Vector2[]> ConstellationPaths = new List<Vector2[]>();

        private enum Frame
        {
            Casting,
            Idle1,
            Idle2,
            Idle3,
            Idle4,
            Idle5,
            Idle6,
            Idle7,
            Idle8
        }

        public ref float AI_State => ref NPC.ai[0];
        public ref float AI_Timer => ref NPC.ai[1];
        public ref float AI_RotationNumber => ref NPC.ai[2];
        public ref float AI_CastTimerMax => ref NPC.ai[3];
        public ref float AI_CastTimer => ref NPC.localAI[3];
        internal bool ShowCastStart => Main.netMode == NetmodeID.SinglePlayer && AI_State == (float)ActionState.Idle ||
            Main.netMode == NetmodeID.MultiplayerClient && AI_State == (float)ActionState.Casting && !wasCasting;
        internal bool IsPlayingCastAnimation => AI_State == (float)ActionState.Casting || KeepCastSprite;
        public bool IsPhaseTwo { get; private set; }
        internal int Phase2TransitionStartingLife { get; private set; }
        internal bool IsCastingPhase2Transition => Phase2TransitionStartingLife > 0;
        //Should work in singleplayer and mp, different than how I did the other bosses but is cleaner?
        private bool CanBeginPhase2Transition => Main.netMode != NetmodeID.MultiplayerClient && !IsPhaseTwo &&
            AI_State == (float)ActionState.Idle && AI_Timer >= AttackTimer && NPC.life < NPC.lifeMax * 0.1;

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 9;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.DontDoHardmodeScaling[Type] = true;
            NPCID.Sets.CantTakeLunchMoney[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, new NPCID.Sets.NPCBestiaryDrawModifiers()
            {
                Hide = true
            });
        }

        public override void SetDefaults()
        {
            NPC.boss = true;
            Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/Boss/GoddessOfMemory/EvenStarsMustFallRemix");
            NPC.lifeMax = 330000;
            NPC.damage = 20;
            NPC.defense = 500;
            NPC.knockBackResist = 0f;
            NPC.width = 100;
            NPC.height = 100;
            NPC.scale = 1f;
            NPC.npcSlots = 1f;
            NPC.aiStyle = -1;
            NPC.lavaImmune = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.value = 0f;
            NPC.netAlways = true;
            DrawOffsetY = 0;
        }

        public override void ResetEffects()
        {
            NPC.defense = NPC.defDefense;
        }

        public override bool CanHitPlayer(Player target, ref int cooldownSlot)
        {
            return IsSpearCharging && AI_State == (float)ActionState.PersistentCast;
        }

        public override void ModifyIncomingHit(ref NPC.HitModifiers modifiers)
        {
            if (IsPhaseTwo)//Damage reduction so the phase better lines up with its intended 2 min duration (and so the enrage isn't unbeatable, theres HP drain too)
            {
                int elapsedSeconds = phaseCombatTimer / 60;
                const int slowDecaySeconds = 100;
                float damageTakenPercent = 1f + 0.5f * Math.Min(elapsedSeconds, slowDecaySeconds) + Math.Max(0, elapsedSeconds - slowDecaySeconds);
                modifiers.FinalDamage *= Math.Min(damageTakenPercent, 100f) / 100f;
            }
        }

        public override void OnSpawn(IEntitySource source)
        {
            remainingPhases.Clear();
            remainingIntermissions.Clear();
            int[] intermissionArenas = GoddessOfMemoryArenaSystem.GetArenaIds(false);
            for (int i = 1; i < intermissionArenas.Length; i++)
            {
                remainingIntermissions.Add(intermissionArenas[i]);
            }

            lastPhase = 0;
            lastIntermission = 1;
            if (GoddessOfMemoryArenaSystem.IsActive)
            {
                NPC.Center = GoddessOfMemoryArenaSystem.GetBossSpawnCenter();
                NPC.velocity = Vector2.Zero;
            }
            //start the OGV cutscene. Played here instead of on Subworld entry to try and fix desync issue
            IntroCutsceneTimeLeft = IntroCutsceneDuration;
            NPC.dontTakeDamage = true;
            NPC.netUpdate = true;
        }

        private static int DrawFromPool(List<int> pool, int[] arenas, int previous)
        {
            if (pool.Count == 0)
            {
                foreach (int arena in arenas)
                {
                    pool.Add(arena);
                }
            }

            int previousIndex = pool.IndexOf(previous);
            bool excludePrevious = previousIndex >= 0 && pool.Count > 1;
            int index = Main.rand.Next(pool.Count - (excludePrevious ? 1 : 0));
            if (excludePrevious && index >= previousIndex)
            {
                index++;
            }

            int selected = pool[index];
            pool.RemoveAt(index);
            return selected;
        }

        public void ChangeArena(bool isPhase, int arena = 0)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                return;
            }

            int[] arenas = GoddessOfMemoryArenaSystem.GetArenaIds(isPhase);
            if (arena != 0 && !arenas.Contains(arena))
            {
                return;
            }

            if (isPhase)
            {
                if (arena == 0)
                {
                    arena = DrawFromPool(remainingPhases, arenas, lastPhase);
                }

                remainingPhases.Remove(arena);
                lastPhase = arena;
            }
            else
            {
                if (arena == 0)
                {
                    arena = DrawFromPool(remainingIntermissions, arenas, lastIntermission);
                }

                remainingIntermissions.Remove(arena);
                lastIntermission = arena;
            }

            if (!IsPhaseTwo && GoddessOfMemoryArenaSystem.IsActive &&
                (GoddessOfMemoryArenaSystem.ActiveIsPhase != isPhase || GoddessOfMemoryArenaSystem.ActiveArena != arena))
            {
                NPC.defDefense = Math.Max(0, NPC.defDefense - 100);
                NPC.defense = NPC.defDefense;
            }

            GoddessOfMemoryArenaSystem.ChangeArena(NPC, isPhase, arena);
            NPC.netUpdate = true;
        }

        private bool UpdateIntroCutscene()
        {
            if (IntroCutsceneTimeLeft <= 0)
            {
                return false;
            }

            NPC.noGravity = true;
            NPC.velocity = Vector2.Zero;
            if (IntroCutsceneTimeLeft == IntroCutsceneDuration)
            {
                PlayVoice(StarsAboveAudio.GoddessOfMemory_FateItself);
            }
            IntroCutsceneTimeLeft--;

            if (IntroCutsceneTimeLeft == 0)
            {
                NPC.dontTakeDamage = false;
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    NPC.netUpdate = true;
                }
            }

            return true;
        }

        internal void BeginPhase2TransitionCast()
        {
            Phase2TransitionStartingLife = NPC.life;
            NPC.dontTakeDamage = true;
            InitializePhase2TransitionCast(playVoice: true);
        }

        internal void BeginPhase2TransitionCutscene()
        {
            Phase2TransitionStartingLife = 0;
            IsPhaseTwo = true;
            NPC.defDefense = 0;
            NPC.defense = 0;
            phaseCombatTimer = 0;
            Phase2TransitionCutsceneTimeLeft = Phase2TransitionCutsceneDuration;
            GoddessOfMemoryArenaSystem.ChangeArena(NPC, true, GoddessOfMemoryArenaSystem.FinalArena);
            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Vector2.Zero,
                    ModContent.ProjectileType<GoddessOfMemoryBehindHeadEffect>(), 0, 0f, Main.myPlayer);
            }

            InitializePhase2TransitionCutsceneAudio();
        }

        private bool UpdatePhase2TransitionCutscene()
        {
            if (Phase2TransitionCutsceneTimeLeft <= 0)
            {
                return false;
            }

            NPC.noGravity = true;
            NPC.velocity = Vector2.Zero;
            if (Main.netMode != NetmodeID.MultiplayerClient || Phase2TransitionCutsceneTimeLeft > 1)
            {
                Phase2TransitionCutsceneTimeLeft--;
            }

            int cutsceneTimer = Phase2TransitionCutsceneDuration - Phase2TransitionCutsceneTimeLeft;
            if (!playedPhase2TransitionOath && cutsceneTimer >= Phase2TransitionOathTime)
            {
                playedPhase2TransitionOath = true;
                if (cutsceneTimer < Phase2TransitionOathTime + CutsceneFadeDuration)
                {
                    PlayVoice(StarsAboveAudio.GoddessOfMemory_MayTheStarsAboveBeMyWitness);
                }
            }

            if (Phase2TransitionCutsceneTimeLeft == 0)
            {
                NPC.dontTakeDamage = false;
                NPC.netUpdate = true;
            }

            return true;
        }

        private void InitializePhase2TransitionCast(bool playVoice)
        {
            if (Main.netMode == NetmodeID.Server)
            {
                return;
            }

            Player player = Main.LocalPlayer;
            if (player.active && player.dead)
            {
                player.respawnTimer = 0;
                player.ghost = false;
                player.Spawn(PlayerSpawnContext.ReviveFromDeath);
            }

            UpdatePhase2TransitionMusic();
            if (!phaseTwoMusicStarted)
            {
                Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/silence");
            }

            if (playVoice)
            {
                PlayVoice(StarsAboveAudio.GoddessOfMemory_SoItHasComeToThis);
            }
        }

        private void InitializePhase2TransitionCutsceneAudio()
        {
            UpdatePhase2TransitionMusic();
            if (!Main.dedServ && Phase2TransitionCutsceneTimeLeft > Phase2TransitionCutsceneDuration - CutsceneFadeDuration)
            {
                SoundEngine.PlaySound(StarsAboveAudio.SFX_GoddessOfMemoryPhaseChange);
            }
        }

        private void UpdatePhase2TransitionMusic()
        {
            if (Main.dedServ || phaseTwoMusicStarted || (!IsPhaseTwo && AI_CastTimerMax - AI_CastTimer > 60))
            {
                return;
            }

            Music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/Boss/GoddessOfMemory/StarThatWontLookBack");
            phaseTwoMusicStarted = true;
            if (!IsPhaseTwo)
            {
                PlayVoice(StarsAboveAudio.GoddessOfMemory_VeryWell);
            }
        }

        internal void BeginHammerOfRecognition()
        {
            hammerHitPlayers.Clear();
        }

        internal void RegisterHammerOfRecognition(int identity)
        {
            hammerHitPlayers[identity] = new HashSet<int>();
        }

        internal void HealFromHammerOfRecognition(int identity, int playerIndex, int damage)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient || !NPC.active || NPC.life <= 0 || AI_State == (float)ActionState.Dying ||
                IsCastingPhase2Transition || Phase2TransitionCutsceneTimeLeft > 0 ||
                playerIndex < 0 || playerIndex >= Main.maxPlayers || !Main.player[playerIndex].active || damage <= 0 ||
                !hammerHitPlayers.TryGetValue(identity, out HashSet<int> hitPlayers) || !hitPlayers.Add(playerIndex))
            {
                return;
            }

            int heal = Math.Min(Math.Max(damage, 100), NPC.lifeMax - NPC.life);
            if (heal <= 0)
            {
                return;
            }

            NPC.life += heal;
            NPC.netUpdate = true;
            if (Main.netMode == NetmodeID.Server)
            {
                NetMessage.SendData(MessageID.CombatTextInt, number: unchecked((int)Color.LightGreen.PackedValue), number2: NPC.Center.X,
                    number3: NPC.Top.Y - 20f, number4: heal);
            }
            else
            {
                CombatText.NewText(new Rectangle((int)NPC.Center.X, (int)NPC.Top.Y - 20, 0, 0), Color.LightGreen, heal);
                SoundEngine.PlaySound(SoundID.Item29 with { MaxInstances = 0 }, NPC.Center);
            }
        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo)
        {
            return 0f;
        }

        public override bool CheckActive()
        {
            return false;
        }

        public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
        {
            NPC.lifeMax = (int)(NPC.lifeMax * bossAdjustment * balance);
        }

        public override void BossLoot(ref int potionType)
        {
            potionType = ItemID.None;
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.RemoveWhere(rule => true);
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<Items.Materials.StellarRemnant>(), 1, 120, 120));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<Items.Materials.CelestialPrincessGenesisPrecursor>(), 1));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<Items.Placeable.EvenStarsMustFallRemixMusicBox>(), 1));
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<Items.Placeable.StarThatWontLookBackMusicBox>(), 1));
        }

        public override bool CheckDead()
        {
            if (!IsPhaseTwo || Phase2TransitionCutsceneTimeLeft > 0)
            {
                NPC.life = IsPhaseTwo ? NPC.lifeMax : 1;
                NPC.netUpdate = true;
                return false;
            }

            if (AI_State != (float)ActionState.Dying)
            {
                AI_State = (float)ActionState.Dying;
                AI_Timer = 0f;
                AI_CastTimer = 0f;
                AI_CastTimerMax = 0f;
                NPC.damage = 0;
                NPC.life = 1;
                NPC.dontTakeDamage = true;
                NPC.netUpdate = true;
                return false;
            }

            if (AI_Timer < 20f)
            {
                NPC.life = 1;
                return false;
            }

            return true;
        }

        internal static bool PlayVoice(SoundStyle voice)
        {
            if (!Main.dedServ && ModContent.GetInstance<StarsAboveConfigClient>().OriginalBossVoices)
            {
                return SoundEngine.PlaySound(voice).IsValid;
            }

            return false;
        }

        public override void OnKill()
        {
            DownedBossSystem.RecordSubworldBossDefeat(DownedBossSystem.SubworldBoss.GoddessOfMemory);
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(AI_CastTimer);
            writer.Write(SpearChargeDestination.X);
            writer.Write(SpearChargeDestination.Y);
            writer.Write(Phase2MoveDestination.X);
            writer.Write(Phase2MoveDestination.Y);
            writer.Write(SkullSpawnX);
            writer.Write(CandleOfPromiseSide);
            writer.Write(IntroCutsceneTimeLeft);
            writer.Write(Phase2TransitionStartingLife);
            writer.Write(IsPhaseTwo);
            writer.Write(Phase2TransitionCutsceneTimeLeft);
            writer.Write(phaseCombatTimer);
            writer.Write(NPC.defDefense);
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            bool wasCastingPhase2Transition = IsCastingPhase2Transition;
            bool wasPhaseTwo = IsPhaseTwo;
            AI_CastTimer = reader.ReadSingle();
            SpearChargeDestination = new Vector2(reader.ReadSingle(), reader.ReadSingle());
            Phase2MoveDestination = new Vector2(reader.ReadSingle(), reader.ReadSingle());
            SkullSpawnX = reader.ReadSingle();
            CandleOfPromiseSide = reader.ReadInt32();
            IntroCutsceneTimeLeft = reader.ReadInt32();
            Phase2TransitionStartingLife = reader.ReadInt32();
            IsPhaseTwo = reader.ReadBoolean();
            Phase2TransitionCutsceneTimeLeft = reader.ReadInt32();
            phaseCombatTimer = reader.ReadInt32();
            int defense = reader.ReadInt32();
            if (NPC.defDefense != defense)
            {
                NPC.defDefense = defense;
                NPC.defense = defense;
            }

            NPC.dontTakeDamage = IntroCutsceneTimeLeft > 0 || IsCastingPhase2Transition || Phase2TransitionCutsceneTimeLeft > 0 || AI_State == (float)ActionState.Dying;

            if (!wasPhaseTwo && IsPhaseTwo)
            {
                InitializePhase2TransitionCutsceneAudio();
            }
            else if (!wasCastingPhase2Transition && IsCastingPhase2Transition)
            {
                InitializePhase2TransitionCast(AI_CastTimer < CutsceneFadeDuration);
            }
            else if (IsCastingPhase2Transition)
            {
                UpdatePhase2TransitionMusic();
            }
        }

        public override void AI()
        {
            if (!IsHiddenBeforeIntro)
            {
                Lighting.AddLight(NPC.Center, Vector3.One);
            }

            IsSpearCharging = false;

            for (int i = 0; i < Main.maxPlayers; i++)
            {
                Player player = Main.player[i];
                if (player.active)
                {
                    player.AddBuff(ModContent.BuffType<CelestialAugury>(), 2, quiet: true);
                    if (Phase2TransitionCutsceneTimeLeft > 0 && !player.dead && !player.ghost)
                    {
                        player.AddBuff(ModContent.BuffType<Buffs.Invincibility>(), Math.Max(2, Phase2TransitionCutsceneTimeLeft), quiet: true);
                    }
                }
            }

            NPC.velocity *= 0.98f;

            if (AI_State == (float)ActionState.Dying)
            {
                DeathAnimation();
                return;
            }

            bool noLivingTarget = CheckForPartyWipe();
            if (!NPC.active || UpdateIntroCutscene() || UpdatePhase2TransitionCutscene() || (noLivingTarget && !IsCastingPhase2Transition))
            {
                return;
            }

            if (!IsCastingPhase2Transition)
            {
                phaseCombatTimer++;
                if (phaseCombatTimer % 60 == 0 && Main.netMode != NetmodeID.MultiplayerClient)
                {
                    long elapsedSeconds = phaseCombatTimer / 60;
                    int drainPerThousand = IsPhaseTwo ? 2 : 3;
                    long totalDrain = NPC.lifeMax * elapsedSeconds * drainPerThousand / 1000;
                    long previousDrain = NPC.lifeMax * (elapsedSeconds - 1) * drainPerThousand / 1000;
                    NPC.life = Math.Max(IsPhaseTwo ? 0 : 1, NPC.life - (int)(totalDrain - previousDrain));
                    NPC.netUpdate = true;
                    if (NPC.life == 0)
                    {
                        NPC.checkDead();
                        return;
                    }
                }
            }

            AttackTimer = Main.expertMode ? 100 : 120;
            if (!noLivingTarget)
            {
                NPC.direction = Main.player[NPC.target].Center.X < NPC.Center.X ? -1 : 1;
            }

            SuppressCastSprite = false;
            KeepCastSprite = false;

            switch (AI_State)
            {
                case (float)ActionState.Spawning:
                    SpawnAnimation();
                    break;
                case (float)ActionState.Idle:
                    Idle();
                    break;
                case (float)ActionState.Casting:
                    Casting();
                    break;
                case (float)ActionState.PersistentCast:
                    PersistentCast();
                    break;
            }

            if (IsCastingPhase2Transition || CanBeginPhase2Transition)
            {
                Phase2Transition(NPC);
            }
            else if (AI_Timer >= AttackTimer && IsPhaseTwo)
            {
                switch (AI_RotationNumber)
                {
                    default:
                    case 0:
                        AI_RotationNumber = 0;
                        ChaoticConstellation(Main.player[NPC.target], NPC);
                        break;
                    case 1:
                        ScytheOfCausalityTrio(Main.player[NPC.target], NPC);
                        break;
                    case 2:
                        ConstellationCardinalFocusPlayers(Main.player[NPC.target], NPC);
                        break;
                    case 3:
                        AuthorityOfMemories1(Main.player[NPC.target], NPC);
                        break;
                    case 4:
                        ConstellationCardinalIntercardinal(Main.player[NPC.target], NPC);
                        break;
                    case 5:
                        GoddessOfMemoryPhase2Move(Main.player[NPC.target], NPC);
                        break;
                    case 6:
                        CandleOfPromiseRandomSidePhase2(Main.player[NPC.target], NPC);
                        break;
                    case 7:
                        ScytheOfCausalityBigButterfly(Main.player[NPC.target], NPC);
                        break;
                    case 8:
                        GoddessOfMemoryPhase2Move(Main.player[NPC.target], NPC);
                        break;
                    case 9:
                        TomeOfStorms(Main.player[NPC.target], NPC);
                        break;
                    case 10:
                        PistolsOfGravity(Main.player[NPC.target], NPC);
                        break;
                    case 11:
                        GoddessOfMemoryPhase2MoveToCenter(Main.player[NPC.target], NPC);
                        break;
                    case 12:
                        LyreOfNature(Main.player[NPC.target], NPC);
                        break;
                    case 13:
                        GoddessOfMemoryPhase2Move(Main.player[NPC.target], NPC);
                        break;
                    case 14:
                        SpearOfNavigationThrown(Main.player[NPC.target], NPC);
                        break;
                    case 15:
                        RailgunOfSymphonics(Main.player[NPC.target], NPC);
                        break;
                    case 16:
                        ConstellationTrailing(Main.player[NPC.target], NPC);
                        break;
                    case 17:
                        HammerOfRecognition(Main.player[NPC.target], NPC);
                        break;
                    case 18:
                        AuthorityOfMemories2(Main.player[NPC.target], NPC);
                        break;
                    case 19:
                        TerminusAxiomLaser(Main.player[NPC.target], NPC);
                        break;
                    case 20:
                        EndlessLamentPhase2(Main.player[NPC.target], NPC);
                        break;
                    case 21:
                        ConstellationMirroredTarget(Main.player[NPC.target], NPC);
                        break;
                    case 22:
                        TerminusAxiomSlash(Main.player[NPC.target], NPC);
                        break;
                    case 23:
                        EndlessLamentPhase2(Main.player[NPC.target], NPC);
                        break;
                    case 24:
                        HammerOfRecognitionFocusTarget(Main.player[NPC.target], NPC);
                        break;
                    case 25:
                        StarRainCenter(Main.player[NPC.target], NPC);
                        break;
                    case 26:
                        ScytheOfCausality(Main.player[NPC.target], NPC);
                        break;
                    case 27:
                        GoddessOfMemoryPhase2MoveToCenter(Main.player[NPC.target], NPC);
                        break;
                    case 28:
                        AuthorityOfMemories3(Main.player[NPC.target], NPC);
                        break;
                    case 29:
                        ChaoticConstellation(Main.player[NPC.target], NPC);
                        break;
                    case 30:
                        TomeOfStorms(Main.player[NPC.target], NPC);
                        break;
                    case 31:
                        RailgunOfSymphonics(Main.player[NPC.target], NPC);
                        break;
                    case 32:
                        TerminusAxiomLaser(Main.player[NPC.target], NPC);
                        break;
                    case 33:
                        RailgunOfSymphonics(Main.player[NPC.target], NPC);
                        break;
                    case 34:
                        CandleOfPromiseRandomSidePhase2(Main.player[NPC.target], NPC);
                        break;
                    case 35:
                        ConstellationTrailing(Main.player[NPC.target], NPC);
                        break;
                    case 36:
                        StarRainCenter(Main.player[NPC.target], NPC);
                        break;
                    case 37:
                        TerminusAxiomSlash(Main.player[NPC.target], NPC);
                        break;
                    case 38:
                        TerminusAxiomLaser(Main.player[NPC.target], NPC);
                        break;
                }
            }
            else if (AI_Timer >= AttackTimer)
            {
                switch (AI_RotationNumber)
                {             
                    case 0:
                        ArenaChangePhase1(Main.player[NPC.target], NPC);
                        break;
                    case 1:
                        ConstellationMirroredTarget(Main.player[NPC.target], NPC);
                        break;
                    case 2:
                        EdictOfTheEnd(Main.player[NPC.target], NPC);
                        break;
                    case 3:
                        ConstellationTrailing(Main.player[NPC.target], NPC);
                        break;
                    case 4:
                        CandleOfPromiseRandomSide(Main.player[NPC.target], NPC);
                        break;
                    case 5:
                        ConstellationCardinalFocusPlayers(Main.player[NPC.target], NPC);
                        break;
                    case 6:
                        SpearOfNavigation(Main.player[NPC.target], NPC);
                        break;
                    case 7:
                        SpearOfNavigation(Main.player[NPC.target], NPC);
                        break;
                    case 8:
                        GoddessOfMemoryTeleportToArenaCenter(Main.player[NPC.target], NPC);
                        break;
                    case 9:
                        ConstellationTrailing(Main.player[NPC.target], NPC);
                        break;
                    case 10:
                        HammerOfRecognition(Main.player[NPC.target], NPC);
                        break;
                    case 11:
                        CandleOfPromiseRandomSide(Main.player[NPC.target], NPC);
                        break;
                    case 12:
                        ConstellationMirroredTarget(Main.player[NPC.target], NPC);
                        break;
                    case 13:
                        ConstellationCardinalIntercardinal(Main.player[NPC.target], NPC);
                        break;
                    case 14:
                        SpearOfNavigation(Main.player[NPC.target], NPC);
                        break;
                    case 15:
                        HammerOfRecognition(Main.player[NPC.target], NPC);
                        break;
                    case 16:
                        HammerOfRecognitionFocusTarget(Main.player[NPC.target], NPC);
                        break;
                    case 17:
                        ArenaChangeIntermission(Main.player[NPC.target], NPC);
                        break;
                    case 18:
                        SpearOfNavigation(Main.player[NPC.target], NPC);
                        break;
                    case 19:
                        RailgunOfSymphonics(Main.player[NPC.target], NPC);
                        break;
                    case 20:
                        StarRainCenter(Main.player[NPC.target], NPC);
                        break;
                    case 21:
                        RailgunOfSymphonics(Main.player[NPC.target], NPC);
                        break;
                    case 22:
                        ArenaChangePhase2(Main.player[NPC.target], NPC);
                        break;
                    case 23:
                        TerminusAxiomLaser(Main.player[NPC.target], NPC);
                        break;
                    case 24:
                        FirstAndFinalStarfarerRandomWall(Main.player[NPC.target], NPC);
                        break;
                    case 25:
                        GoddessOfMemoryTeleportToPlayer(Main.player[NPC.target], NPC);
                        break;
                    case 26:
                        RailgunOfSymphonics(Main.player[NPC.target], NPC);
                        break;
                    case 27:
                        HungeringVoid(Main.player[NPC.target], NPC);
                        break;
                    case 28:
                        TerminusAxiomSlash(Main.player[NPC.target], NPC);
                        break;
                    case 29:
                        SpearOfNavigationThrown(Main.player[NPC.target], NPC);
                        break;
                    case 30:
                        TomeOfStorms(Main.player[NPC.target], NPC);
                        break;
                    case 31:
                        HammerOfRecognitionFocusTarget(Main.player[NPC.target], NPC);
                        break;
                    case 32:
                        SpearOfNavigation(Main.player[NPC.target], NPC);
                        break;
                    case 33:
                        SpearOfNavigation(Main.player[NPC.target], NPC);
                        break;
                    case 34:
                        ArenaChangeIntermission(Main.player[NPC.target], NPC);
                        break;
                    case 35:
                        HungeringVoid(Main.player[NPC.target], NPC);
                        break;
                    case 36:
                        FirstAndFinalStarfarerEye(Main.player[NPC.target], NPC);
                        break;
                    case 37:
                        SpearOfNavigation(Main.player[NPC.target], NPC);
                        break;
                    case 38:
                        GoddessOfMemoryTeleportToArenaCenter(Main.player[NPC.target], NPC);
                        break;
                    case 39:
                        PistolsOfGravity(Main.player[NPC.target], NPC);
                        break;
                    case 40:
                        ConstellationCardinalIntercardinal(Main.player[NPC.target], NPC);
                        break;
                    case 41:
                        ConstellationMirroredTarget(Main.player[NPC.target], NPC);
                        break;
                    case 42:
                        ArenaChangePhase3(Main.player[NPC.target], NPC);
                        break;
                    case 43:
                        TerminusAxiomConstantBeam(Main.player[NPC.target], NPC);
                        break;
                    case 44:
                        ScytheOfCausality(Main.player[NPC.target], NPC);
                        break;
                    case 45:
                        FirstAndFinalStarfarerPlantera(Main.player[NPC.target], NPC);
                        break;
                    case 46:
                        RailgunOfSymphonics(Main.player[NPC.target], NPC);
                        break;
                    case 47:
                        StarRainCenter(Main.player[NPC.target], NPC);
                        break;
                    case 48:
                        GoddessOfMemoryTeleportToPlayer(Main.player[NPC.target], NPC);
                        break;
                    case 49:
                        ScytheOfCausalityTrio(Main.player[NPC.target], NPC);
                        break;
                    case 50:
                        SpearOfNavigation(Main.player[NPC.target], NPC);
                        break;
                    case 51:
                        ArenaChangeIntermission(Main.player[NPC.target], NPC);
                        break;
                    case 52:
                        HammerOfRecognition(Main.player[NPC.target], NPC);
                        break;
                    case 53:
                        EndlessLamentPhase1(Main.player[NPC.target], NPC);
                        break;
                    case 54:
                        CandleOfPromiseRandomSide(Main.player[NPC.target], NPC);
                        break;
                    case 55:
                        ConstellationMirroredTarget(Main.player[NPC.target], NPC);
                        break;
                    case 56:
                        CandleOfPromiseRandomSide(Main.player[NPC.target], NPC);
                        break;
                    case 57:
                        TerminusAxiomLaser(Main.player[NPC.target], NPC);
                        break;
                    case 58:
                        SpearOfNavigation(Main.player[NPC.target], NPC);
                        break;
                    case 59:
                        ArenaChangePhase4(Main.player[NPC.target], NPC);
                        break;
                    case 60:
                        CurseOfTheArdor(Main.player[NPC.target], NPC);
                        break;
                    case 61:
                        ConstellationTrailing(Main.player[NPC.target], NPC);
                        break;
                    case 62:
                        SpearOfNavigation(Main.player[NPC.target], NPC);
                        break;
                    case 63:
                        TerminusAxiomSlash(Main.player[NPC.target], NPC);
                        break;
                    case 64:
                        SpearOfNavigationThrown(Main.player[NPC.target], NPC);
                        break;
                    case 65:
                        GoddessOfMemoryTeleportToArenaCenter(Main.player[NPC.target], NPC);
                        break;
                    case 66:
                        TerminusAxiomLaser(Main.player[NPC.target], NPC);
                        break;
                    case 67:
                        HammerOfRecognition(Main.player[NPC.target], NPC);
                        break;
                    case 68:
                        RailgunOfSymphonics(Main.player[NPC.target], NPC);
                        break;
                    case 69:
                        ConstellationCardinalIntercardinal(Main.player[NPC.target], NPC);
                        break;
                    case 70:
                        ArenaChangeIntermission(Main.player[NPC.target], NPC);
                        break;
                    case 71:
                        TomeOfStorms(Main.player[NPC.target], NPC);
                        break;
                    case 72:
                        TerminusAxiomLaser(Main.player[NPC.target], NPC);
                        break;
                    case 73:
                        EndlessLamentPhase1(Main.player[NPC.target], NPC);
                        break;
                    case 74:
                        FirstAndFinalStarfarerSkeletron(Main.player[NPC.target], NPC);
                        break;
                    case 75:
                        ConstellationCardinalFocusPlayers(Main.player[NPC.target], NPC);
                        break;
                    case 76:
                        TerminusAxiomLaser(Main.player[NPC.target], NPC);
                        break;
                    case 77:
                        StarRainCenter(Main.player[NPC.target], NPC);
                        break;
                    case 78:
                        SpearOfNavigation(Main.player[NPC.target], NPC);
                        break;
                    default:
                        AI_RotationNumber = 0;
                        break;
                }
                /*
                switch (AI_RotationNumber)
                {
                    case 0:
                        ConstellationMirroredTarget(Main.player[NPC.target], NPC);
                        break;
                    case 1:
                        ConstellationCardinalFocusPlayers(Main.player[NPC.target], NPC);
                        break;
                    case 2:
                        ConstellationCardinalIntercardinal(Main.player[NPC.target], NPC);
                        break;
                    case 3:
                        ConstellationTrailing(Main.player[NPC.target], NPC);
                        break;
                    case 4:
                        if (onlyOnePlayerAlive)
                        {
                            ConstellationTrailing(Main.player[NPC.target], NPC);
                        }
                        else
                        {
                            Expungence(Main.player[NPC.target], NPC);
                        }
                        break;
                    case 5:
                        ArenaChangePhase1(Main.player[NPC.target], NPC);
                        break;
                    case 6:
                        EdictOfTheEnd(Main.player[NPC.target], NPC);   
                        break;
                    case 7:
                        if (onlyOnePlayerAlive)
                        {
                            ConstellationTrailing(Main.player[NPC.target], NPC);
                        }
                        else
                        {
                            Expungence(Main.player[NPC.target], NPC);
                        }
                        break;
                    case 8:
                        ConstellationMirroredTarget(Main.player[NPC.target], NPC);
                        break;
                    case 9:
                        ConstellationCardinalFocusPlayers(Main.player[NPC.target], NPC);
                        break;
                    case 10:
                        ConstellationCardinalIntercardinal(Main.player[NPC.target], NPC);
                        break;
                    case 11:
                        ConstellationTrailing(Main.player[NPC.target], NPC);
                        break;
                    case 12:
                        ArenaChangeIntermission(Main.player[NPC.target], NPC);
                        break;
                    default:
                        AI_RotationNumber = 0;
                        break;
                }
                */
            }

            MaintainCastSprite();
            EmitCastRing();
            UpdateCastBar();
        }

        private void MaintainCastSprite()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient || !IsPlayingCastAnimation ||
                SuppressCastSprite || IsCastingPhase2Transition || FindActiveSprite() != null)
            {
                return;
            }

            Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Vector2.Zero, ModContent.ProjectileType<GoddessOfMemoryCast>(), 0, 0f, Main.myPlayer);
        }

        private void EmitCastRing()
        {
            if (Main.dedServ || AI_State != (float)ActionState.Casting || AI_CastTimerMax <= 0f || (int)AI_CastTimer % 3 != 0)
            {
                return;
            }

            float duration = AI_CastTimerMax;
            float progress = MathHelper.Clamp(AI_CastTimer / duration, 0f, 1f);
            if (progress >= 1f)
            {
                return;
            }

            float radius = 240f * (1f - progress);
            float inwardSpeed = 240f / duration;
            Vector2 center = NPC.Center;
            for (int i = 0; i < 48; i++)
            {
                Vector2 direction = (MathHelper.TwoPi * i / 48f).ToRotationVector2();
                Dust dust = Dust.NewDustPerfect(center + direction * radius, DustID.GemRuby, -direction * inwardSpeed, 0, default, 1.1f);
                dust.noGravity = true;
                dust.noLight = false;
            }
        }

        private Projectile FindActiveSprite()
        {
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile projectile = Main.projectile[i];
                if (projectile.active && projectile.ModProjectile is GoddessOfMemorySpriteProjectile)
                {
                    return projectile;
                }
            }

            return null;
        }

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            if (IsHiddenBeforeIntro)
            {
                return false;
            }

            Projectile sprite = FindActiveSprite();
            Texture2D godRays = ModContent.Request<Texture2D>("StarsAbove/Effects/GodRays").Value;
            Vector2 drawPosition = NPC.Center - screenPos;
            Vector2 origin = godRays.Size() * 0.5f;
            float rotation = Main.GlobalTimeWrappedHourly * 0.12f;
            float opacity = NPC.Opacity * (sprite?.Opacity ?? 1f);
            Color color = new Color(255, 255, 255, 0) * opacity;
            spriteBatch.Draw(godRays, drawPosition, null, color * 0.3f, rotation, origin, NPC.scale * 1.7f, SpriteEffects.None, 0f);
            spriteBatch.Draw(godRays, drawPosition, null, color * 0.45f, -rotation, origin, NPC.scale * 1.1f, SpriteEffects.None, 0f);
            if (sprite == null)
            {
                Texture2D texture = IsPhaseTwo ? ModContent.Request<Texture2D>(Texture + "Phase2").Value : TextureAssets.Npc[Type].Value;
                SpriteEffects effects = NPC.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
                spriteBatch.Draw(texture, drawPosition, NPC.frame, NPC.GetAlpha(drawColor), NPC.rotation, NPC.frame.Size() * 0.5f, NPC.scale, effects, 0f);
            }

            return false;
        }

        private void UpdateCastBar()
        {
            if (Main.netMode == NetmodeID.Server)
            {
                return;
            }

            var bossPlayer = Main.LocalPlayer.GetModPlayer<BossPlayer>();
            bossPlayer.GoddessOfMemoryBarActive = true;
            bossPlayer.CastTime = AI_State == (float)ActionState.Casting ? (int)AI_CastTimer : 0;
            bossPlayer.CastTimeMax = AI_State == (float)ActionState.Casting ? (int)AI_CastTimerMax : 0;

            wasCasting = AI_State == (float)ActionState.Casting;
            if (!wasCasting)
            {
                bossPlayer.NextAttack = "";
            }
        }

        internal bool CheckForPartyWipe()
        {
            if (!NPC.active || AI_State == (float)ActionState.Dying)
            {
                return false;
            }

            if (!NPC.HasValidTarget)
            {
                NPC.TargetClosest(false);
            }

            if (NPC.HasValidTarget)
            {
                return false;
            }

            NPC.velocity = Vector2.Zero;
            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                NPC.active = false;
                if (Main.netMode == NetmodeID.Server)
                {
                    NetMessage.SendData(MessageID.SyncNPC, number: NPC.whoAmI);
                }

                GoddessOfMemoryArenaSystem.BeginWipeExit();
            }

            return true;
        }

        public override void FindFrame(int frameHeight)
        {
            NPC.spriteDirection = NPC.direction;
            bool isCasting = !SuppressCastSprite && !IsCastingPhase2Transition &&
                (AI_State == (float)ActionState.Casting || AI_State == (float)ActionState.PersistentCast);

            if (IsHiddenBeforeIntro || isCasting)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y = (int)Frame.Casting * frameHeight;
                return;
            }

            NPC.frame.Y = ((int)Frame.Idle1 + (int)(NPC.frameCounter / IdleFrameDuration)) * frameHeight;
            NPC.frameCounter = (NPC.frameCounter + 1) % (8 * IdleFrameDuration);
        }

        public override bool? CanFallThroughPlatforms()
        {
            return false;
        }

        private void DeathAnimation()
        {
            if (AI_Timer == 0f && IsPhaseTwo)
            {
                PlayVoice(StarsAboveAudio.GoddessOfMemory_GoddessOfMemoryDeathQuote);
            }

            NPC.dontTakeDamage = true;
            NPC.noGravity = true;
            NPC.velocity *= 0.95f;
            AI_Timer++;
            NPC.alpha = (int)(255f * MathHelper.Clamp(AI_Timer / 20f, 0f, 1f));

            if (!Main.dedServ && !checkedPostBattleReward && Main.LocalPlayer.active && !Main.LocalPlayer.dead)
            {
                checkedPostBattleReward = true;
                var modPlayer = Main.LocalPlayer.GetModPlayer<StarsAbovePlayer>();
                if (modPlayer.goddessOfMemoryPostBattleDialogue == 2 && !Main.LocalPlayer.HasItemInAnyInventory(ModContent.ItemType<Items.Consumables.SpatialMemoriam>()))
                {
                    Main.LocalPlayer.QuickSpawnItem(Main.LocalPlayer.GetSource_GiftOrReward(), ModContent.ItemType<Items.Consumables.SpatialMemoriam>());
                }
            }

            if (AI_Timer >= 20f)
            {
                if (!Main.dedServ && Main.LocalPlayer.active && !Main.LocalPlayer.dead)
                {
                    var modPlayer = Main.LocalPlayer.GetModPlayer<StarsAbovePlayer>();
                    if (modPlayer.goddessOfMemoryPostBattleDialogue != 2 && !modPlayer.VNDialogueActive && !modPlayer.starfarerDialogue)
                    {
                        if (modPlayer.chosenStarfarer == 1)
                        {
                            modPlayer.dialogueScrollTimer = 0;
                            modPlayer.dialogueScrollNumber = 0;
                            modPlayer.sceneProgression = 0;
                            modPlayer.sceneID = 39;
                            modPlayer.VNDialogueActive = true;
                            modPlayer.goddessOfMemoryPostBattleDialogue = 1;
                        }
                        if (modPlayer.chosenStarfarer == 2)
                        {
                            modPlayer.dialogueScrollTimer = 0;
                            modPlayer.dialogueScrollNumber = 0;
                            modPlayer.sceneProgression = 0;
                            modPlayer.sceneID = 40;
                            modPlayer.VNDialogueActive = true;
                            modPlayer.goddessOfMemoryPostBattleDialogue = 1;
                        }
                    }
                }

                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    NPC.life = 0;
                    NPC.HitEffect(0, 0);
                    NPC.checkDead();
                    if (Main.netMode == NetmodeID.Server)
                    {
                        NetMessage.SendData(MessageID.SyncNPC, number: NPC.whoAmI);
                    }
                }
            }
        }

        private void SpawnAnimation()
        {
            AI_Timer = 0f;
            AI_RotationNumber = 0f;
            AI_CastTimer = 0f;
            AI_CastTimerMax = 0f;
            AI_State = (float)ActionState.Idle;
            NPC.netUpdate = true;
        }

        private void Idle()
        {
            NPC.noGravity = true;
            if (AI_Timer < AttackTimer)
            {
                AI_Timer++;
                if (AI_Timer == 0f)
                {
                    AI_Timer = AttackTimer;
                }
            }
        }

        private void Casting()
        {
            AI_CastTimer++;
            if (IsCastingPhase2Transition)
            {
                UpdatePhase2TransitionMusic();
            }
        }

        private void PersistentCast()
        {
        }
    }
}
