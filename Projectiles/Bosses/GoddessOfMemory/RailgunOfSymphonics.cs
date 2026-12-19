using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StarsAbove.NPCs.GoddessOfMemory;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using static StarsAbove.NPCs.AttackLibrary.AttackLibrary;

namespace StarsAbove.Projectiles.Bosses.GoddessOfMemory
{
    public class RailgunOfSymphonics : ModProjectile
    {
        private const int ShotDelay = 60;
        private const int TelegraphLength = 6400;

        private int FiringSide => Projectile.velocity.X > 0f ? 1 : -1;
        private float BaseRotation => MathHelper.WrapAngle(Projectile.velocity.ToRotation() - (FiringSide == -1 ? MathHelper.Pi : 0f));
        private Vector2 MuzzleOffset => new Vector2(FiringSide * 49f, -2f);

        private static NPC GetActiveBoss()
        {
            int bossIndex = NPC.FindFirstNPC(ModContent.NPCType<GoddessOfMemoryBoss>());
            return bossIndex >= 0 && bossIndex < Main.maxNPCs && Main.npc[bossIndex].ai[0] != (float)ActionState.Dying ? Main.npc[bossIndex] : null;
        }

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.DrawScreenCheckFluff[Projectile.type] = TelegraphLength + 50;
        }

        public override void SetDefaults()
        {
            Projectile.width = 100;
            Projectile.height = 34;
            Projectile.aiStyle = -1;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 84;
        }

        public override bool ShouldUpdatePosition() => false;

        public override void AI()
        {
            if (Main.netMode != NetmodeID.MultiplayerClient && GetActiveBoss() == null)
            {
                Projectile.Kill();
                return;
            }

            int time = (int)Projectile.ai[2]++;
            float opacity = MathHelper.Clamp(Math.Min(time, Projectile.timeLeft) / 12f, 0f, 1f);
            Projectile.alpha = (int)((1f - opacity) * 255f);
            if (time != ShotDelay)
            {
                return;
            }

            Vector2 muzzle = Projectile.Center + MuzzleOffset.RotatedBy(BaseRotation);
            if (!Main.dedServ)
            {
                SoundEngine.PlaySound(SoundID.Item11, muzzle);
            }

            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                return;
            }

            Projectile.NewProjectile(Projectile.GetSource_FromThis(), muzzle, Projectile.velocity * 28f,
                ModContent.ProjectileType<GoddessOfMemoryShot>(), Projectile.damage, 0f, Main.myPlayer);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            SpriteEffects effects = FiringSide == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            int shotTime = (int)Projectile.ai[2] - ShotDelay - 1;
            float rotation = BaseRotation - FiringSide * GoddessOfMemoryGunEffects.GetRecoilRotation(shotTime);
            Vector2 muzzle = Projectile.Center + MuzzleOffset.RotatedBy(rotation);
            float aimAngle = FiringSide == 1 ? rotation : MathHelper.Pi + rotation;
            if (shotTime < 0)
            {
                float charge = MathHelper.Clamp(1f + shotTime / (float)ShotDelay, 0f, 1f);
                Effects.ThreadOfFateBeam.DrawRedIndicator(muzzle, muzzle + Projectile.velocity * TelegraphLength, charge);
            }

            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Color.White * (1f - Projectile.alpha / 255f),
                rotation, texture.Size() * 0.5f, Projectile.scale, effects, 0f);

            GoddessOfMemoryGunEffects.DrawMuzzleFlash(muzzle, aimAngle, shotTime);
            return false;
        }
    }
}
