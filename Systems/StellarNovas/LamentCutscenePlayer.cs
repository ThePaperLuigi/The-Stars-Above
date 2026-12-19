using StarsAbove.Projectiles.StellarNovas.LamentMournDespair;
using StarsAbove.Utilities;
using Terraria.DataStructures;
using Terraria.GameContent;

namespace StarsAbove.Systems
{
    public class LamentCutscenePlayer : ModPlayer
    {
        /*
        private const int CaptureWhiteHoldDuration = 29;
        private const int CaptureFadeDuration = 18;
        private const float CaptureZoom = 0.6f;
        private const float SecondCaptureZoom = (1f + CaptureZoom) * 1.2f - 1f;
        internal const int SecondCaptureCutTime = LamentCoffin.CaptureReturnDuration + CaptureWhiteHoldDuration + CaptureFadeDuration + 1;
        */
        private const int ReleaseDuration = 24;
        internal const float CaptureRiderLift = 40f;
        internal const int FinishHoldDuration = 30;
        internal const int ActorFadeStep = 4;
        internal const int ActorFadeDuration = (255 + ActorFadeStep - 1) / ActorFadeStep;
        private LamentCoffin coffin;
        private LamentCoffin bossSwingCoffin;
        private Vector2 mountedPosition;
        private Vector2 focus;
        private PlayerSittingHelper originalSitting;
        private int direction;
        private int releaseTimeLeft;
        private int finishHoldTimeLeft;
        private int finishCoffinIdentity;
        private float cameraWeight;
        /*
        private float releaseZoom;
        */

        internal LamentCoffin CaptureCoffin => !IsHoldingFinish && coffin != null && coffin.Projectile.active && coffin.Projectile.ModProjectile == coffin
            && !Player.dead && !Player.ghost && coffin.CaptureTimer > 0 ? coffin : null;
        internal LamentCoffin BossSwingCoffin => bossSwingCoffin != null && bossSwingCoffin.Projectile.active && bossSwingCoffin.Projectile.ModProjectile == bossSwingCoffin
            && !Player.dead && !Player.ghost && bossSwingCoffin.BossSwingTimer >= 0 ? bossSwingCoffin : null;
        internal bool IsHoldingFinish => finishHoldTimeLeft > 0 && !Player.dead && !Player.ghost;
        internal float FinishHoldProgress => Utils.GetLerpValue(FinishHoldDuration, 1f, finishHoldTimeLeft, true);
        internal Vector2 FinishCoffinPosition { get; private set; }
        internal bool DrawMonochrome => CaptureCoffin?.CaptureTimer >= LamentCoffin.CaptureReturnDuration;
        /*
        internal float Zoom => cameraWeight * (CaptureCoffin?.CaptureTimer >= SecondCaptureCutTime ? SecondCaptureZoom : releaseZoom);

        internal float BlackAlpha
        {
            get
            {
                int timer = CaptureCoffin?.CaptureTimer ?? 0;
                if (timer < LamentCoffin.CaptureReturnDuration)
                {
                    return Utils.GetLerpValue(0f, 48f, timer, true);
                }

                int fadeStartTime = timer < SecondCaptureCutTime
                    ? SecondCaptureCutTime - 1 - CaptureFadeDuration / 2
                    : SecondCaptureCutTime + CaptureWhiteHoldDuration;
                return Utils.GetLerpValue(fadeStartTime, fadeStartTime + CaptureFadeDuration, timer, true);
            }
        }
        */
        internal float Zoom => 0.6f * cameraWeight;

        internal float BlackAlpha
        {
            get
            {
                int timer = CaptureCoffin?.CaptureTimer ?? 0;
                return timer < LamentCoffin.CaptureReturnDuration ? Utils.GetLerpValue(0f, 20f, timer, true) : 0f;
            }
        }

        public override void OnEnterWorld()
        {
            coffin = null;
            bossSwingCoffin = null;
            finishHoldTimeLeft = 0;
            releaseTimeLeft = 0;
            cameraWeight = 0f;
        }

        public override void UpdateDead()
        {
            ReleasePlayer();
            bossSwingCoffin = null;
            releaseTimeLeft = 0;
            cameraWeight = 0f;
        }

        /*
        public override void PreUpdate()
        {
            if (finishHoldTimeLeft > 0)
            {
                finishHoldTimeLeft--;
            }

            if (CaptureCoffin == null && !IsHoldingFinish)
            {
                ReleasePlayer();
                if (Player.ownedProjectileCounts[ModContent.ProjectileType<LamentCoffin>()] > 0)
                {
                    foreach (Projectile projectile in Main.projectile)
                    {
                        if (projectile.active && projectile.owner == Player.whoAmI && projectile.ModProjectile is LamentCoffin capture && capture.CaptureTimer > 0)
                        {
                            coffin = capture;
                            mountedPosition = Player.Center;
                            originalSitting = Player.sitting;
                            direction = capture.CaptureDestination.X < Player.Center.X ? -1 : 1;
                            Player.RemoveAllGrapplingHooks();
                            Player.mount.Dismount(Player);
                            break;
                        }
                    }
                }
            }

            if (CaptureCoffin is LamentCoffin activeCoffin)
            {
                focus = Vector2.Lerp(Player.Center, activeCoffin.CaptureDestination, 0.5f);
                cameraWeight = EaseHelper.OutQuad(Utils.GetLerpValue(0f, LamentCoffin.CaptureReturnDuration, activeCoffin.CaptureTimer, true));
                releaseZoom = activeCoffin.CaptureTimer >= SecondCaptureCutTime ? SecondCaptureZoom : CaptureZoom;
                releaseTimeLeft = ReleaseDuration;
            }
            else
            {
                ReleaseCamera();
            }
        }
        */

        public override void PreUpdate()
        {
            if (finishHoldTimeLeft > 0)
            {
                finishHoldTimeLeft--;
            }

            if (CaptureCoffin is LamentCoffin activeCoffin)
            {
                focus = Vector2.Lerp(Player.Center, activeCoffin.CaptureDestination, 0.5f);
                cameraWeight = EaseHelper.OutQuad(Utils.GetLerpValue(0f, LamentCoffin.CaptureReturnDuration, activeCoffin.CaptureTimer, true));
                releaseTimeLeft = ReleaseDuration;
            }
            else
            {
                if (!IsHoldingFinish)
                {
                    ReleasePlayer();
                }
                ReleaseCamera();
            }
        }

        public override void SetControls()
        {
            if (CaptureCoffin == null && !IsHoldingFinish)
            {
                return;
            }

            Player.controlLeft = false;
            Player.controlRight = false;
            Player.controlUp = false;
            Player.controlDown = false;
            Player.controlJump = false;
            Player.controlHook = false;
            Player.controlMount = false;
            Player.controlUseItem = false;
            Player.controlUseTile = false;
            Player.controlThrow = false;
        }

        public override void PreUpdateMovement()
        {
            if (CaptureCoffin != null || IsHoldingFinish)
            {
                Player.gravity = 0f;
                Player.velocity = Vector2.Zero;
            }
        }

        /*
        public override void PostUpdate()
        {
            LamentCoffin activeCoffin = CaptureCoffin;
            if (activeCoffin == null && !IsHoldingFinish)
            {
                return;
            }

            float lift = activeCoffin == null ? 1f : EaseHelper.OutQuad(Utils.GetLerpValue(21.6f, LamentCoffin.CaptureReturnDuration, activeCoffin.CaptureTimer, true));
            Vector2 seatPosition = mountedPosition - Vector2.UnitY * Player.gravDir * (40f * lift);
            Player.position += Collision.TileCollision(Player.position, seatPosition - Player.Center, Player.width, Player.height);
            Player.velocity = Vector2.Zero;
            Player.fallStart = (int)(Player.position.Y / 16f);
            Player.direction = direction;
            Player.sitting = new PlayerSittingHelper { isSitting = true };
        }
        */

        public override void PostUpdate()
        {
            LamentCoffin activeCoffin = CaptureCoffin;
            if (activeCoffin == null && !IsHoldingFinish)
            {
                return;
            }

            float lift = activeCoffin == null ? 1f : EaseHelper.OutQuad(Utils.GetLerpValue(9f, LamentCoffin.CaptureReturnDuration, activeCoffin.CaptureTimer, true));
            Vector2 seatPosition = mountedPosition - Vector2.UnitY * Player.gravDir * (CaptureRiderLift * lift);
            Player.position += Collision.TileCollision(Player.position, seatPosition - Player.Center, Player.width, Player.height);
            Player.velocity = Vector2.Zero;
            Player.fallStart = (int)(Player.position.Y / 16f);
            Player.direction = direction;
            Player.sitting = new PlayerSittingHelper { isSitting = true };
        }

        public override void ModifyScreenPosition()
        {
            if (Player.whoAmI == Main.myPlayer && cameraWeight > 0f)
            {
                Vector2 screenCenter = new Vector2(Main.screenWidth, Main.screenHeight) * 0.5f;
                Main.screenPosition = Vector2.Lerp(Main.screenPosition, focus - screenCenter, cameraWeight);
            }
        }

        public override void ModifyDrawInfo(ref PlayerDrawSet drawInfo)
        {
            if (drawInfo.headOnlyRender || CaptureCoffin != null || IsHoldingFinish || BossSwingCoffin is not LamentCoffin bossSwing)
            {
                return;
            }

            float riderOffset = -bossSwing.BossRiderLift * Player.gravDir;
            drawInfo.Position.Y += riderOffset;
            drawInfo.ItemLocation.Y += riderOffset;
            drawInfo.isSitting = true;
            drawInfo.sittingIndex = 0;
            drawInfo.seatYOffset = -4f * Player.gravDir;
            drawInfo.torsoOffset = drawInfo.seatYOffset;
        }

        internal void TrackCapture(LamentCoffin capture)
        {
            if (coffin == capture)
            {
                return;
            }

            coffin = capture;
            mountedPosition = Player.Center;
            originalSitting = Player.sitting;
            direction = capture.CaptureDestination.X < Player.Center.X ? -1 : 1;
            Player.RemoveAllGrapplingHooks();
            Player.mount.Dismount(Player);
        }

        internal void TrackBossSwing(LamentCoffin swingingCoffin)
        {
            bossSwingCoffin = swingingCoffin;
        }

        internal LamentCoffin GetActorCoffin(int identity)
        {
            if (CaptureCoffin is LamentCoffin capture && capture.Projectile.identity == identity)
            {
                return capture;
            }

            return BossSwingCoffin is LamentCoffin bossSwing && bossSwing.Projectile.identity == identity
                && bossSwing.BossSwingTimer < LamentCoffin.BossSwingDuration ? bossSwing : null;
        }

        /*
        internal void HoldFinish(LamentCoffin finishedCoffin)
        {
            if (coffin == finishedCoffin)
            {
                finishHoldTimeLeft = FinishHoldDuration;
                finishCoffinIdentity = finishedCoffin.Projectile.identity;
                FinishCoffinPosition = finishedCoffin.Projectile.Center;
                ReleaseCamera();
            }
        }
        */

        internal void HoldFinish(LamentCoffin finishedCoffin)
        {
            if (coffin == finishedCoffin)
            {
                finishHoldTimeLeft = FinishHoldDuration;
                finishCoffinIdentity = finishedCoffin.Projectile.identity;
                FinishCoffinPosition = finishedCoffin.Projectile.Center;
                ReleaseCamera();
            }
        }

        internal bool IsHoldingFinishFor(int identity)
        {
            return IsHoldingFinish && finishCoffinIdentity == identity;
        }

        /*
        private void ReleaseCamera()
        {
            if (releaseTimeLeft > 0)
            {
                cameraWeight = 1f - EaseHelper.OutQuad(1f - --releaseTimeLeft / (float)ReleaseDuration);
            }
        }
        */

        private void ReleaseCamera()
        {
            if (releaseTimeLeft > 0)
            {
                cameraWeight = 1f - EaseHelper.OutQuad(1f - --releaseTimeLeft / (float)ReleaseDuration);
            }
        }

        private void ReleasePlayer()
        {
            finishHoldTimeLeft = 0;
            if (coffin != null)
            {
                Player.sitting = originalSitting;
                coffin = null;
            }
        }
    }
}
