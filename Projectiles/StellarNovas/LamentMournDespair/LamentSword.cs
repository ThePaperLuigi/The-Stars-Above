using System.Collections.Generic;
using StarsAbove.Systems;
using StarsAbove.Utilities;
using Terraria.GameContent;
using Terraria.ID;

namespace StarsAbove.Projectiles.StellarNovas.LamentMournDespair
{
    public class LamentSword : ModProjectile
    {
        private const float WindupDegrees = -45f;
        private const float StartFollowThroughSpeed = 0.1f;
        private readonly Dust[] swingDust = new Dust[64];
        private int swingDustCount;
        private float followThroughSpeed = StartFollowThroughSpeed;

        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.timeLeft = LamentCoffin.ExecutionTime + LamentCutscenePlayer.FinishHoldDuration + LamentCutscenePlayer.ActorFadeDuration + 1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.netImportant = true;
            Projectile.hide = true;
            Projectile.alpha = 255;
            Projectile.scale = 1f;
        }

        public override bool? CanDamage()
        {
            return false;
        }

        /*
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            LamentCutscenePlayer cutscene = player.GetModPlayer<LamentCutscenePlayer>();
            int coffinIdentity = (int)Projectile.ai[0];
            LamentCoffin coffin = cutscene.GetActorCoffin(coffinIdentity);
            bool holdingFinish = cutscene.IsHoldingFinishFor(coffinIdentity);
            Projectile.Center = GetRiderCenter(player, cutscene);
            if (coffin != null)
            {
                bool bossSwing = coffin.BossSwingTimer >= 0;
                int timer = bossSwing ? coffin.BossSwingTimer : coffin.CaptureTimer;
                int executionTime = bossSwing ? LamentCoffin.BossSwingDuration : LamentCoffin.ExecutionTime;
                int swingStartTime = executionTime - 6;
                Projectile.spriteDirection = bossSwing ? player.direction : (coffin.CaptureDestination.X >= player.Center.X).ToDirectionInt();
                if (timer < swingStartTime)
                {
                    Projectile.rotation = GetWindupRotation(player, coffin, swingStartTime);
                }
                else
                {
                    float swing = Utils.GetLerpValue(swingStartTime, executionTime, timer, true);
                    Swing(swing);
                }
                Projectile.alpha = 0;
            }
            else if (Projectile.alpha < 255)
            {
                if (holdingFinish)
                {
                    followThroughSpeed = MathHelper.Lerp(StartFollowThroughSpeed, 0.025f, cutscene.FinishHoldProgress);
                }
                Projectile.rotation -= followThroughSpeed * Projectile.Opacity * Projectile.spriteDirection * player.gravDir;
                if (!holdingFinish)
                {
                    Projectile.alpha = System.Math.Min(255, Projectile.alpha + 8);
                    if (Projectile.alpha == 255)
                    {
                        Projectile.Kill();
                    }
                }
            }

            if (coffin != null || holdingFinish || cutscene.BossSwingCoffin?.Projectile.identity == coffinIdentity)
            {
                float bladeAngle = Projectile.rotation + new Vector2(Projectile.spriteDirection, -player.gravDir).ToRotation();
                float armAngle = bladeAngle - player.bodyRotation - player.fullRotation;
                player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, armAngle * player.gravDir - MathHelper.PiOver2);
            }
        }

        private float GetWindupRotation(Player player, LamentCoffin coffin, int swingStartTime)
        {
            float windup = coffin.CaptureTimer < LamentCutscenePlayer.SecondCaptureCutTime ? 0f : 1f;
            if (coffin.BossSwingTimer >= 0)
            {
                windup = Utils.GetLerpValue(0f, swingStartTime, coffin.BossSwingTimer, true);
            }

            float poseDegrees = MathHelper.Lerp(-75f, WindupDegrees, windup);
            float bladeAngle = new Vector2(Projectile.spriteDirection, 0f).ToRotation()
                + MathHelper.ToRadians(poseDegrees) * Projectile.spriteDirection * player.gravDir;
            return bladeAngle - new Vector2(Projectile.spriteDirection, -player.gravDir).ToRotation();
        }
        */

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            LamentCutscenePlayer cutscene = player.GetModPlayer<LamentCutscenePlayer>();
            int coffinIdentity = (int)Projectile.ai[0];
            LamentCoffin coffin = cutscene.GetActorCoffin(coffinIdentity);
            bool holdingFinish = cutscene.IsHoldingFinishFor(coffinIdentity);
            Projectile.Center = GetRiderCenter(player, cutscene);
            if (coffin != null)
            {
                bool bossSwing = coffin.BossSwingTimer >= 0;
                int timer = bossSwing ? coffin.BossSwingTimer : coffin.CaptureTimer;
                int windupStartTime = bossSwing ? 0 : LamentCoffin.CaptureReturnDuration;
                int executionTime = bossSwing ? LamentCoffin.BossSwingDuration : LamentCoffin.ExecutionTime;
                int swingStartTime = executionTime - 6;
                Projectile.spriteDirection = bossSwing ? player.direction : (coffin.CaptureDestination.X >= player.Center.X).ToDirectionInt();
                if (timer < swingStartTime)
                {
                    float windup = Utils.GetLerpValue(windupStartTime, swingStartTime, timer, true);
                    float poseDegrees = MathHelper.Lerp(-75f, WindupDegrees, windup);
                    float bladeAngle = new Vector2(Projectile.spriteDirection, 0f).ToRotation()
                        + MathHelper.ToRadians(poseDegrees) * Projectile.spriteDirection * player.gravDir;
                    Projectile.rotation = bladeAngle - new Vector2(Projectile.spriteDirection, -player.gravDir).ToRotation();
                }
                else
                {
                    float swing = Utils.GetLerpValue(swingStartTime, executionTime, timer, true);
                    Swing(swing);
                }
                Projectile.alpha = 0;
            }
            else if (Projectile.alpha < 255)
            {
                if (holdingFinish)
                {
                    followThroughSpeed = MathHelper.Lerp(StartFollowThroughSpeed, 0.025f, cutscene.FinishHoldProgress);
                }
                Projectile.rotation -= followThroughSpeed * Projectile.Opacity * Projectile.spriteDirection * player.gravDir;
                if (!holdingFinish)
                {
                    Projectile.alpha = System.Math.Min(255, Projectile.alpha + 8);
                    if (Projectile.alpha == 255)
                    {
                        Projectile.Kill();
                    }
                }
            }

            if (coffin != null || holdingFinish || cutscene.BossSwingCoffin?.Projectile.identity == coffinIdentity)
            {
                float bladeAngle = Projectile.rotation + new Vector2(Projectile.spriteDirection, -player.gravDir).ToRotation();
                float armAngle = bladeAngle - player.bodyRotation - player.fullRotation;
                player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, armAngle * player.gravDir - MathHelper.PiOver2);
            }
        }

        private static Vector2 GetRiderCenter(Player player, LamentCutscenePlayer cutscene)
        {
            if (cutscene.CaptureCoffin == null && !cutscene.IsHoldingFinish && cutscene.BossSwingCoffin is LamentCoffin bossSwing)
            {
                return player.Center - Vector2.UnitY * bossSwing.BossRiderLift * player.gravDir;
            }

            return player.Center;
        }

        internal void FinishSwing()
        {
            Player player = Main.player[Projectile.owner];
            Projectile.Center = GetRiderCenter(player, player.GetModPlayer<LamentCutscenePlayer>());
            Swing(1f);
            Projectile.alpha = 0;
        }

        private void Swing(float swingProgress)
        {
            Player player = Main.player[Projectile.owner];
            float swingDirection = Projectile.spriteDirection * player.gravDir;
            float windupAngle = new Vector2(Projectile.spriteDirection, 0f).ToRotation() + MathHelper.ToRadians(WindupDegrees) * swingDirection;
            float finishAngle = windupAngle - MathHelper.TwoPi * swingDirection;
            float angleProgress = EaseHelper.InQuad(swingProgress);
            float bladeAngle = MathHelper.Lerp(windupAngle, finishAngle, angleProgress);
            Projectile.rotation = bladeAngle - new Vector2(Projectile.spriteDirection, -player.gravDir).ToRotation();
            if (Main.dedServ)
            {
                return;
            }

            int dustCount = 1 + (int)(angleProgress * (swingDust.Length - 1));
            while (swingDustCount < dustCount)
            {
                float progress = swingDustCount / (float)(swingDust.Length - 1);
                float angle = MathHelper.Lerp(windupAngle, finishAngle, progress);
                Vector2 offset = angle.ToRotationVector2();
                Vector2 velocity = offset.RotatedBy(-MathHelper.PiOver2 * swingDirection) * MathHelper.Lerp(0.4f, 1.5f, progress);
                Dust dust = Dust.NewDustPerfect(Projectile.Center + offset * (127.3f * Projectile.scale), DustID.LifeDrain,
                    velocity, 70, default, MathHelper.Lerp(1f, 2f, progress));
                dust.noGravity = true;
                dust.customData = this;
                swingDust[swingDustCount++] = dust;
            }
        }

        internal void DrawSwingDust()
        {
            for (int i = 0; i < swingDustCount; i++)
            {
                Dust dust = swingDust[i];
                if (dust.active && dust.type == DustID.LifeDrain && dust.customData == this)
                {
                    Main.spriteBatch.Draw(TextureAssets.Dust.Value, dust.position - Main.screenPosition, dust.frame,
                        Color.Black, dust.rotation, new Vector2(4f), dust.scale, SpriteEffects.None, 0f);
                }
            }
        }

        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            overPlayers.Add(index);
        }

        /*
        public override bool PreDraw(ref Color lightColor)
        {
            Player player = Main.player[Projectile.owner];
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            SpriteEffects effects = Projectile.spriteDirection == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            if (player.gravDir == -1f)
            {
                effects |= SpriteEffects.FlipVertically;
            }

            LamentCutscenePlayer cutscene = player.GetModPlayer<LamentCutscenePlayer>();
            Vector2 riderCenter = GetRiderCenter(player, cutscene);
            float rotation = Projectile.rotation;
            int swingStartTime = LamentCoffin.ExecutionTime - 6;
            if (cutscene.CaptureCoffin is LamentCoffin coffin && coffin.Projectile.identity == (int)Projectile.ai[0]
                && coffin.CaptureTimer < swingStartTime)
            {
                rotation = GetWindupRotation(player, coffin, swingStartTime);
            }

            Main.EntitySpriteDraw(texture, riderCenter - Main.screenPosition, null, Color.White * Projectile.Opacity,
                rotation, texture.Size() * 0.5f, Projectile.scale, effects);
            return false;
        }
        */

        public override bool PreDraw(ref Color lightColor)
        {
            Player player = Main.player[Projectile.owner];
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            SpriteEffects effects = Projectile.spriteDirection == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            if (player.gravDir == -1f)
            {
                effects |= SpriteEffects.FlipVertically;
            }

            Vector2 riderCenter = GetRiderCenter(player, player.GetModPlayer<LamentCutscenePlayer>());
            Main.EntitySpriteDraw(texture, riderCenter - Main.screenPosition, null, Color.White * Projectile.Opacity,
                Projectile.rotation, texture.Size() * 0.5f, Projectile.scale, effects);
            return false;
        }
    }
}
