using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StarsAbove.Buffs;
using StarsAbove.Buffs.StellarNovas;
using StarsAbove.Gores;
using StarsAbove.Systems;
using StarsAbove.Utilities;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using static Terraria.ModLoader.ModContent;

namespace StarsAbove.Projectiles.StellarNovas.LamentMournDespair
{
    public class LamentCoffin : ModProjectile
    {
        private const string ChainTexturePath = "StarsAbove/Projectiles/StellarNovas/LamentMournDespair/LamentChain";
        private const int BossReturnDuration = 18;
        private const int BossDismountDuration = 12;
        /*
        internal const int CaptureReturnDuration = 72;
        internal const int ExecutionTime = CaptureReturnDuration + 108;
        internal const int BossSwingDuration = 45;
        */
        internal const int CaptureReturnDuration = 30;
        internal const int ExecutionTime = CaptureReturnDuration + 45;
        internal const int BossSwingDuration = ExecutionTime - CaptureReturnDuration;
        internal const float TravelSpeed = 40f;

        private enum AIState
        {
            Launching,
            Returning,
            Captured,
            BossReturn,
            BossSwing
        }

        private AIState CurrentAIState
        {
            get => (AIState)Projectile.ai[1];
            set => Projectile.ai[1] = (float)value;
        }

        private ref float StateTimer => ref Projectile.ai[2];
        internal int CaptureTimer { get; private set; }
        internal int BossSwingTimer => CurrentAIState == AIState.BossSwing ? (int)StateTimer : -1;
        internal float BossRiderLift => 40f * EaseHelper.OutQuad(Utils.GetLerpValue(0f, 24f, BossSwingTimer, true))
            * (1f - EaseHelper.OutQuad(Utils.GetLerpValue(BossSwingDuration, BossSwingDuration + BossDismountDuration, BossSwingTimer, true)));
        internal Vector2 BossCoffinOrigin => returnStart;
        internal Vector2 CaptureDestination { get; private set; }

        private int bossIndex = -1;
        private int bossType;
        private bool asphodene;
        private Vector2 returnStart;
        private LamentCapturedNPC capturedNPC;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.DrawScreenCheckFluff[Projectile.type] = 3700;
        }

        public override void SetDefaults()
        {
            Projectile.width = 62;
            Projectile.height = 96;
            Projectile.aiStyle = -1;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 480;
            Projectile.netImportant = true;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
        }

        public override bool? CanDamage()
        {
            return false;
        }

        public override bool? CanCutTiles()
        {
            return false;
        }

        public override bool ShouldUpdatePosition()
        {
            return CurrentAIState == AIState.Launching;
        }

        public override void OnSpawn(IEntitySource source)
        {
            if (Main.myPlayer == Projectile.owner)
            {
                asphodene = Main.player[Projectile.owner].GetModPlayer<StarsAbovePlayer>().chosenStarfarer == 1;
            }
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (!player.active || player.dead)
            {
                Projectile.Kill();
                return;
            }

            float previousX = Projectile.Center.X;
            switch (CurrentAIState)
            {
                case AIState.Launching:
                    StateTimer++;
                    Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
                    if (Main.myPlayer == Projectile.owner)
                    {
                        CheckForTarget(player);
                    }
                    if (CurrentAIState == AIState.Launching && StateTimer > 21)
                    {
                        CurrentAIState = AIState.Returning;
                        StateTimer = 0f;
                        Projectile.velocity = Vector2.Zero;
                        Projectile.netUpdate = true;
                    }
                    break;
                case AIState.Returning:
                    Projectile.rotation = (player.MountedCenter - Projectile.Center).ToRotation() - MathHelper.PiOver2;
                    Projectile.Center = Projectile.Center.MoveTowards(player.MountedCenter, TravelSpeed);
                    if (Projectile.Center == player.MountedCenter)
                    {
                        if (Main.myPlayer == Projectile.owner)
                        {
                            player.GetModPlayer<StarsAbovePlayer>().activateShockwaveEffect = true;
                        }
                        Projectile.Kill();
                    }
                    break;
                case AIState.Captured:
                    UpdateCapture(player);
                    break;
                case AIState.BossReturn:
                    StateTimer++;
                    UpdateBossReturn(player);
                    break;
                case AIState.BossSwing:
                    StateTimer++;
                    UpdateBossSwing(player);
                    break;
            }

            float horizontalMovement = CurrentAIState == AIState.Launching ? Projectile.velocity.X : Projectile.Center.X - previousX;
            if (horizontalMovement != 0f)
            {
                Projectile.spriteDirection = (horizontalMovement > 0f).ToDirectionInt();
            }
        }

        private void CheckForTarget(Player player)
        {
            Vector2 halfLength = new Vector2(0f, 45f).RotatedBy(Projectile.rotation);
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC target = Main.npc[i];
                float collisionPoint = 0f;
                if (!target.CanBeChasedBy(Projectile) || target.life <= 0 || target.townNPC || NPCID.Sets.CountsAsCritter[target.type]
                    || !Collision.CheckAABBvLineCollision(target.position, target.Size, Projectile.Center - halfLength, Projectile.Center + halfLength, 55f, ref collisionPoint))
                {
                    continue;
                }

                if (target.boss)
                {
                    CurrentAIState = AIState.BossReturn;
                    bossIndex = target.whoAmI;
                    bossType = target.type;
                    StateTimer = 0f;
                    Projectile.velocity = Vector2.Zero;
                }
                else
                {
                    LamentCapturedNPC capture = target.GetGlobalNPC<LamentCapturedNPC>();
                    if (!capture.TryCapture(target, Projectile))
                    {
                        continue;
                    }
                    capturedNPC = capture;
                    CurrentAIState = AIState.Captured;
                    Projectile.ai[0] = target.whoAmI;
                    Projectile.ai[2] = target.type;
                    player.ChangeDir((Projectile.Center.X >= player.Center.X).ToDirectionInt());
                    returnStart = Projectile.Center;
                    CaptureDestination = player.Center + new Vector2(132f * player.direction, -2f * LamentCutscenePlayer.CaptureRiderLift * player.gravDir);
                    Projectile.velocity = (CaptureDestination - returnStart) / CaptureReturnDuration;
                    for (int j = 0; j < 72; j++)
                    {
                        Dust dust = Dust.NewDustPerfect(target.Center, DustID.FireworkFountain_Red, Main.rand.NextVector2Circular(10f, 10f), 80, default, Main.rand.NextFloat(0.9f, 1.6f));
                        dust.noGravity = true;
                    }
                    float radius = Math.Max(target.width, target.height) * 0.5f + 12f;
                    for (int j = 0; j < 48; j++)
                    {
                        Vector2 offset = Vector2.UnitX.RotatedBy(j * MathHelper.TwoPi / 48f) * radius;
                        Dust dust = Dust.NewDustPerfect(target.Center + offset, DustID.LifeDrain, offset.SafeNormalize(Vector2.Zero) * 2f, 120, default, 1.2f);
                        dust.noGravity = true;
                    }
                }

                Projectile.netUpdate = true;
                if (CurrentAIState == AIState.Captured)
                {
                    player.AddBuff(BuffType<InvincibilityNoFlash>(), 180);
                    Vector2 dullahanPosition = player.Center + new Vector2(6f * player.direction,
                        (player.height * 0.5f - LamentDullahan.HoofOffset) * player.gravDir);
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), dullahanPosition, Vector2.Zero, ProjectileType<LamentDullahan>(), 0, 0f, Projectile.owner, Projectile.identity);
                }
                return;
            }
        }

        private void UpdateCapture(Player player)
        {
            int targetIndex = (int)Projectile.ai[0];
            if (targetIndex < 0 || targetIndex >= Main.maxNPCs)
            {
                Projectile.Kill();
                return;
            }

            NPC target = Main.npc[targetIndex];
            if (!target.active || target.type != (int)Projectile.ai[2])
            {
                Projectile.Kill();
                return;
            }

            LamentCapturedNPC capture = target.GetGlobalNPC<LamentCapturedNPC>();
            if ((capturedNPC != null && capturedNPC != capture) || !capture.TryCapture(target, Projectile))
            {
                Projectile.Kill();
                return;
            }

            if (capturedNPC == null)
            {
                capturedNPC = capture;
                returnStart = Projectile.Center;
                CaptureDestination = returnStart + Projectile.velocity * CaptureReturnDuration;
                if (Main.netMode == NetmodeID.Server)
                {
                    target.netUpdate = true;
                }
            }
            CaptureTimer++;
            Projectile.rotation = 0f;
            Projectile.Center = Vector2.Lerp(returnStart, CaptureDestination, EaseHelper.OutQuad(MathHelper.Clamp(CaptureTimer / (float)CaptureReturnDuration, 0f, 1f)));
            player.GetModPlayer<LamentCutscenePlayer>().TrackCapture(this);
            target.Center = Projectile.Center;
            target.velocity = Vector2.Zero;

            if (!Main.dedServ && CaptureTimer == ExecutionTime - 20)
            {
                SoundEngine.PlaySound(StarsAboveAudio.SFX_BlackSilenceGreatsword, player.Center);
            }

            if (CaptureTimer >= ExecutionTime && Main.myPlayer == Projectile.owner)
            {
                player.StrikeNPCDirect(target, new NPC.HitInfo { InstantKill = true });
                if (!target.active || target.life <= 0)
                {
                    Projectile.localAI[1] = 1f;
                    if (asphodene)
                    {
                        player.Heal((int)(player.statLifeMax2 * 0.2f));
                    }
                    player.GetModPlayer<WeaponPlayer>().AddBereavement(2);
                    player.GetModPlayer<StarsAbovePlayer>().activateShockwaveEffect = true;
                }
                Projectile.Kill();
            }
        }

        private void UpdateBossReturn(Player player)
        {
            if (Projectile.localAI[0] == 0f)
            {
                Projectile.localAI[0] = 1f;
                returnStart = Projectile.Center;
                if (!Main.dedServ)
                {
                    for (int i = 0; i < 48; i++)
                    {
                        Vector2 direction = Vector2.UnitX.RotatedBy(i * MathHelper.TwoPi / 48f);
                        Dust dust = Dust.NewDustPerfect(returnStart + direction * 24f, DustID.GemAmethyst, direction * 10f, 30, default, 1.5f);
                        dust.noGravity = true;
                    }

                    if (Main.myPlayer == Projectile.owner)
                    {
                        StarsAbovePlayer modPlayer = player.GetModPlayer<StarsAbovePlayer>();
                        modPlayer.screenShakeTimerGlobal = Math.Max(modPlayer.screenShakeTimerGlobal, -95);
                    }

                    Player ally = Main.LocalPlayer;
                    if (ally.active && !ally.dead && WeaponPlayer.SameTeam(ally, player))
                    {
                        ally.AddBuff(BuffType<WildHunt>(), (int)Projectile.ai[0]);
                    }
                }
                if (Main.myPlayer == Projectile.owner)
                {
                    if (asphodene)
                    {
                        player.AddBuff(BuffType<Invincibility>(), 300);
                    }
                    player.GetModPlayer<WeaponPlayer>().AddBereavement(1);
                }
            }

            Projectile.rotation = (player.MountedCenter - Projectile.Center).ToRotation() - MathHelper.PiOver2;
            Projectile.Center = Vector2.Lerp(returnStart, player.MountedCenter, MathHelper.Clamp(StateTimer / BossReturnDuration, 0f, 1f));
            if (StateTimer >= BossReturnDuration && Main.myPlayer == Projectile.owner)
            {
                CurrentAIState = AIState.BossSwing;
                StateTimer = 0f;
                Projectile.netUpdate = true;
                player.GetModPlayer<LamentCutscenePlayer>().TrackBossSwing(this);
                Vector2 dullahanPosition = player.MountedCenter + new Vector2(6f * player.direction,
                    (player.height * 0.5f - LamentDullahan.HoofOffset) * player.gravDir);
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), dullahanPosition, Vector2.Zero, ProjectileType<LamentDullahan>(), 0, 0f, Projectile.owner, Projectile.identity);
            }
        }

        private void UpdateBossSwing(Player player)
        {
            player.GetModPlayer<LamentCutscenePlayer>().TrackBossSwing(this);
            Projectile.Center = player.MountedCenter;
            if (StateTimer == BossSwingDuration && !Main.dedServ)
            {
                FinishSwordSwing();
            }

            if (Main.myPlayer != Projectile.owner)
            {
                return;
            }

            if (StateTimer == BossSwingDuration && bossIndex >= 0 && bossIndex < Main.maxNPCs)
            {
                NPC target = Main.npc[bossIndex];
                Vector2 center = target.active && target.type == bossType ? target.Center : returnStart;
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), center, Vector2.Zero, ProjectileType<LamentLightningEmitter>(), Projectile.damage, 0f, Projectile.owner, bossIndex, 0f, bossType);
            }

            if (StateTimer >= BossSwingDuration + BossDismountDuration)
            {
                Projectile.Kill();
            }
        }

        public override void OnKill(int timeLeft)
        {
            Player player = Main.player[Projectile.owner];
            if (CaptureTimer < CaptureReturnDuration || !player.active || player.dead
                || (Main.myPlayer == Projectile.owner && Projectile.localAI[1] == 0f))
            {
                return;
            }

            player.GetModPlayer<LamentCutscenePlayer>().HoldFinish(this);
            if (Main.dedServ)
            {
                return;
            }

            FinishSwordSwing();

            Vector2 direction = player.Center.DirectionTo(Projectile.Center).SafeNormalize(Vector2.UnitX * player.direction);
            int goreType = GoreType<DamagedLamentCoffin>();
            Vector2 gorePosition = Projectile.Center - TextureAssets.Gore[goreType].Value.Size() * 0.5f;
            Vector2 goreVelocity = direction * 16f - Vector2.UnitY * 8f;
            Gore.NewGorePerfect(Projectile.GetSource_Death(), gorePosition, goreVelocity, goreType);
            if (Main.myPlayer == Projectile.owner)
            {
                player.GetModPlayer<StarsAbovePlayer>().screenShakeTimerGlobal = -85;
            }
            for (int i = 0; i < 140; i++)
            {
                Vector2 velocity = direction.RotatedByRandom(MathHelper.ToRadians(24f)) * Main.rand.NextFloat(6f, 34f);
                Vector2 position = Vector2.Lerp(player.Center, Projectile.Center, Main.rand.NextFloat());
                Dust glow = Dust.NewDustPerfect(position, DustID.FireworkFountain_Red, velocity, 90, default, Main.rand.NextFloat(1.1f, 2.4f));
                glow.noGravity = true;
                Dust blood = Dust.NewDustPerfect(position, DustID.Blood, velocity * 0.8f, 90, default, Main.rand.NextFloat(1f, 2.2f));
                blood.noGravity = true;
                Dust lifeDrain = Dust.NewDustPerfect(position, DustID.LifeDrain, velocity * 0.6f, 120, default, Main.rand.NextFloat(1f, 2f));
                lifeDrain.noGravity = true;
                if (i < 48)
                {
                    Dust spray = Dust.NewDustPerfect(position, DustID.Blood, velocity.RotatedByRandom(MathHelper.ToRadians(15f)), 90, default, Main.rand.NextFloat(1f, 2.2f));
                    spray.noGravity = true;
                }
            }

            Vector2 ringCenter = Vector2.Lerp(player.Center, Projectile.Center, 0.5f);
            float ringRotation = direction.ToRotation() + MathHelper.PiOver2;
            for (int i = 0; i < 48; i++)
            {
                Vector2 radialDirection = Vector2.UnitX.RotatedBy(i * MathHelper.TwoPi / 48f);
                Vector2 ovalDirection = (radialDirection * new Vector2(1f, 0.35f)).RotatedBy(ringRotation);
                Dust oval = Dust.NewDustPerfect(ringCenter + ovalDirection * 18f, DustID.GemRuby, ovalDirection * 10f, 30, default, 1.5f);
                oval.noGravity = true;
                Dust circle = Dust.NewDustPerfect(Projectile.Center + radialDirection * 12f, DustID.FireworkFountain_Red, radialDirection * 9f, 80, default, 1.5f);
                circle.noGravity = true;
            }
        }

        private void FinishSwordSwing()
        {
            foreach (Projectile projectile in Main.projectile)
            {
                if (projectile.active && projectile.owner == Projectile.owner && projectile.ModProjectile is LamentSword sword
                    && (int)projectile.ai[0] == Projectile.identity)
                {
                    sword.FinishSwing();
                    break;
                }
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (CurrentAIState != AIState.BossSwing)
            {
                DrawCoffin(lightColor);
            }
            return false;
        }

        internal void DrawCoffin(Color lightColor)
        {
            float drawRotation = CurrentAIState == AIState.Launching ? Projectile.rotation - MathHelper.PiOver2 : 0f;
            bool facingLeft = Projectile.spriteDirection == -1;
            float chainOffsetX = facingLeft ? -12f : 12f;
            Player player = Main.player[Projectile.owner];
            Vector2 playerArmPosition = player.HandPosition ?? player.RotatedRelativePoint(player.MountedCenter);
            Texture2D chainTexture = Request<Texture2D>(ChainTexturePath).Value;
            Vector2 chainOrigin = chainTexture.Size() / 2f;
            float chainSegmentLength = chainTexture.Height;
            if (chainSegmentLength == 0f)
            {
                chainSegmentLength = 10f;
            }

            for (int end = -1; end <= 1; end += 2)
            {
                Vector2 chainDrawPosition = Projectile.Center + (new Vector2(chainOffsetX, -43f) * (Projectile.scale * end)).RotatedBy(drawRotation);
                Vector2 vectorFromProjectileToPlayerArms = playerArmPosition.MoveTowards(chainDrawPosition, 4f) - chainDrawPosition;
                Vector2 unitVectorFromProjectileToPlayerArms = vectorFromProjectileToPlayerArms.SafeNormalize(Vector2.Zero);
                float chainRotation = unitVectorFromProjectileToPlayerArms.ToRotation() + MathHelper.PiOver2;
                int chainCount = 0;
                float chainLengthRemainingToDraw = vectorFromProjectileToPlayerArms.Length() + chainSegmentLength / 2f;
                while (chainLengthRemainingToDraw > 0f)
                {
                    Color chainDrawColor = Lighting.GetColor((int)chainDrawPosition.X / 16, (int)(chainDrawPosition.Y / 16f));
                    if (chainCount < 2)
                    {
                        chainDrawColor = Color.White;
                    }
                    else if (chainCount < 4)
                    {
                        byte minValue = 140;
                        chainDrawColor.R = Math.Max(minValue, chainDrawColor.R);
                        chainDrawColor.G = Math.Max(minValue, chainDrawColor.G);
                        chainDrawColor.B = Math.Max(minValue, chainDrawColor.B);
                    }
                    Main.spriteBatch.Draw(chainTexture, chainDrawPosition - Main.screenPosition, null, chainDrawColor, chainRotation, chainOrigin, 1f, SpriteEffects.None, 0f);
                    chainDrawPosition += unitVectorFromProjectileToPlayerArms * chainSegmentLength;
                    chainCount++;
                    chainLengthRemainingToDraw -= chainSegmentLength;
                }
            }

            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            SpriteEffects effects = facingLeft ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor), drawRotation, texture.Size() / 2f, Projectile.scale, effects, 0);
        }
    }
}
