using System.Collections.Generic;
using StarsAbove.Systems;
using Terraria.GameContent;

namespace StarsAbove.Projectiles.StellarNovas.LamentMournDespair
{
    public class LamentDullahan : ModProjectile
    {
        internal const float HoofOffset = 48f;

        public override void SetDefaults()
        {
            Projectile.width = 96;
            Projectile.height = 60;
            Projectile.timeLeft = LamentCoffin.ExecutionTime + LamentCutscenePlayer.FinishHoldDuration + LamentCutscenePlayer.ActorFadeDuration + 1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.netImportant = true;
            Projectile.hide = true;
            Projectile.alpha = 255;
        }

        public override bool? CanDamage()
        {
            return false;
        }

        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            LamentCutscenePlayer cutscene = player.GetModPlayer<LamentCutscenePlayer>();
            int coffinIdentity = (int)Projectile.ai[0];
            LamentCoffin coffin = cutscene.GetActorCoffin(coffinIdentity);
            bool holdingFinish = cutscene.IsHoldingFinishFor(coffinIdentity);
            if (coffin != null)
            {
                bool bossSwing = coffin.BossSwingTimer >= 0;
                if (bossSwing)
                {
                    Projectile.spriteDirection = player.direction;
                    Projectile.Center = player.MountedCenter + new Vector2(6f * Projectile.spriteDirection,
                        (player.height * 0.5f - HoofOffset) * player.gravDir);
                }
                else
                {
                    Projectile.spriteDirection = coffin.CaptureDestination.X < player.Center.X ? -1 : 1;
                    Projectile.Center = new Vector2(player.MountedCenter.X + 6f * Projectile.spriteDirection, Projectile.Center.Y);
                }
                Projectile.alpha = System.Math.Max(0, Projectile.alpha - 17);

                if ((bossSwing || coffin.CaptureTimer >= LamentCoffin.CaptureReturnDuration - 2) && Main.myPlayer == Projectile.owner && Projectile.localAI[0] == 0f)
                {
                    Projectile.localAI[0] = 1f;
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero,
                        ModContent.ProjectileType<LamentSword>(), 0, 0f, Projectile.owner, Projectile.ai[0]);
                }
            }
            else if (Projectile.alpha < 255 && !holdingFinish)
            {
                Projectile.alpha = System.Math.Min(255, Projectile.alpha + LamentCutscenePlayer.ActorFadeStep);
                if (Projectile.alpha == 255)
                {
                    Projectile.Kill();
                }
            }

            LamentCoffin bossCoffin = cutscene.BossSwingCoffin;
            if (coffin != null || holdingFinish || bossCoffin?.Projectile.identity == coffinIdentity)
            {
                Vector2 coffinPosition = coffin?.Projectile.Center ?? cutscene.FinishCoffinPosition;
                Vector2 riderCenter = player.MountedCenter;
                if (bossCoffin?.Projectile.identity == coffinIdentity)
                {
                    coffinPosition = bossCoffin.BossCoffinOrigin;
                    riderCenter.Y -= bossCoffin.BossRiderLift * player.gravDir;
                }

                float armAngle = (coffinPosition - riderCenter).ToRotation() - player.bodyRotation - player.fullRotation;
                player.SetCompositeArmBack(true, Player.CompositeArmStretchAmount.Full, armAngle * player.gravDir - MathHelper.PiOver2);
            }
        }

        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCsAndTiles.Add(index);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Color color = Color.Lerp(Color.White, Color.MediumPurple, 0.35f) * Projectile.Opacity;
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            SpriteEffects effects = Projectile.spriteDirection == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            if (Main.player[Projectile.owner].gravDir == -1f)
            {
                effects |= SpriteEffects.FlipVertically;
            }

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, color, 0f,
                texture.Size() * 0.5f, Projectile.scale, effects);
            return false;
        }
    }
}
