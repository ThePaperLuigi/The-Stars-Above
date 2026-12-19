using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StarsAbove.NPCs.GoddessOfMemory;
using StarsAbove.Systems;
using StarsAbove.Utilities;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using static StarsAbove.NPCs.AttackLibrary.AttackLibrary;

namespace StarsAbove.Projectiles.Bosses.GoddessOfMemory
{
    public class TerminusAxiomLaserCannon : ModProjectile
    {
        private const float SpriteRotationOffset = MathHelper.Pi - MathHelper.PiOver4;
        private const float MuzzleDistance = 116f;
        protected virtual int WindupDuration => 60;
        protected virtual bool Continuous => false;
        private float AimAngle => Projectile.ai[1];
        internal Vector2 BeamDirection => (Projectile.rotation - SpriteRotationOffset).ToRotationVector2();
        internal Vector2 Muzzle => Projectile.Center + BeamDirection * MuzzleDistance;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.DrawScreenCheckFluff[Projectile.type] = TerminusAxiomLaser.BeamLength + (int)MuzzleDistance;
        }

        public override void SetDefaults()
        {
            Projectile.width = 24;
            Projectile.height = 24;
            Projectile.aiStyle = -1;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.alpha = 255;
            Projectile.timeLeft = WindupDuration + TerminusAxiomLaser.FireDuration + 1;
        }

        public override bool ShouldUpdatePosition() => false;

        protected virtual float GetAngle(int time, float progress)
        {
            return AimAngle + MathHelper.TwoPi * (1f - EaseHelper.OutQuad(progress));
        }

        public override void AI()
        {
            int bossIndex = NPC.FindFirstNPC(ModContent.NPCType<GoddessOfMemoryBoss>());
            if (bossIndex < 0 || bossIndex >= Main.maxNPCs || Main.npc[bossIndex].ai[0] == (float)ActionState.Dying)
            {
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    Projectile.Kill();
                }

                return;
            }

            int time = (int)Projectile.ai[2]++;
            if (Continuous)
            {
                Projectile.timeLeft = 2;
            }

            float progress = MathHelper.Clamp(time / (float)WindupDuration, 0f, 1f);
            Projectile.rotation = GetAngle(time, progress) + SpriteRotationOffset;
            Projectile.alpha = (int)MathHelper.Lerp(255f, 0f, progress);
            if (time != WindupDuration)
            {
                return;
            }

            if (!Main.dedServ)
            {
                for (int d = 0; d < 15; d++)
                {
                    int dustIndex = Dust.NewDust(Projectile.Center, 0, 0, DustID.LifeDrain, Main.rand.Next(-2, 2), Main.rand.Next(-2, 2), 0, default, 1f);
                    Main.dust[dustIndex].noGravity = true;
                }
                if (!Continuous)
                {
                    Main.LocalPlayer.GetModPlayer<StarsAbovePlayer>().screenShakeTimerGlobal = -80;
                }
                SoundEngine.PlaySound(StarsAboveAudio.SFX_GundamLaser, Muzzle);
            }

            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Muzzle, BeamDirection,
                    ModContent.ProjectileType<TerminusAxiomLaser>(), Projectile.damage, 0f, Projectile.owner, Projectile.identity);
            }
        }

        public override void OnKill(int timeLeft)
        {
            if (!Main.dedServ)
            {
                for (int d = 0; d < 15; d++)
                {
                    int dustIndex = Dust.NewDust(Projectile.Center, 0, 0, DustID.LifeDrain, Main.rand.Next(-2, 2), Main.rand.Next(-2, 2), 0, default, 2f);
                    Main.dust[dustIndex].noGravity = true;
                }
            }

            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                foreach (Projectile beam in Main.ActiveProjectiles)
                {
                    if (beam.ModProjectile is TerminusAxiomLaser && beam.owner == Projectile.owner && (int)beam.ai[0] == Projectile.identity)
                    {
                        beam.Kill();
                    }
                }
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            int time = (int)Projectile.ai[2] - 1;
            if (time >= 0 && time < WindupDuration)
            {
                float charge = Utils.GetLerpValue(0f, WindupDuration, time, clamped: true);
                Vector2 muzzle = Muzzle;
                Effects.ThreadOfFateBeam.DrawRedIndicator(muzzle, muzzle + BeamDirection * TerminusAxiomLaser.BeamLength, charge);
            }

            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Color.White * Projectile.Opacity,
                Projectile.rotation, texture.Size() * 0.5f, Projectile.scale, SpriteEffects.None, 0f);
            return false;
        }
    }
}
