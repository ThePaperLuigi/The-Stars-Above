using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StarsAbove.NPCs.GoddessOfMemory;
using StarsAbove.Systems;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using static StarsAbove.NPCs.AttackLibrary.AttackLibrary;

namespace StarsAbove.Projectiles.Bosses.GoddessOfMemory
{
    public class PistolOfGravity : ModProjectile
    {
        internal const int SpawnDelay = 60;
        private const int ShotInterval = 16;
        private const int OrbitSteps = 12;
        internal const float OrbitRadius = 76f;
        private const int TelegraphLength = 1620;
        private const float MuzzleHeight = -7f;
        private const float OrbitStep = MathHelper.Pi / OrbitSteps;

        private int shotTime = -1;
        private float barrelAngle;
        private bool facingRight = true;

        private float StartAngle => Projectile.ai[1] < 0f ? MathHelper.Pi : 0f;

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
            Projectile.width = 50;
            Projectile.height = 50;
            Projectile.aiStyle = -1;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = SpawnDelay + (OrbitSteps + 1) * ShotInterval + 1;
        }

        public override bool ShouldUpdatePosition() => false;

        public override void AI()
        {
            NPC boss = GetActiveBoss();
            if (boss == null)
            {
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    Projectile.Kill();
                }

                return;
            }

            int time = (int)Projectile.ai[2]++;
            Vector2 bossCenter = boss.Center;
            if (time < 0)
            {
                Projectile.Center = bossCenter + StartAngle.ToRotationVector2() * OrbitRadius;
                return;
            }

            int step = Math.Min(time / ShotInterval, OrbitSteps);
            shotTime = time % ShotInterval;
            float orbitAngle = step * OrbitStep;
            if (step < OrbitSteps)
            {
                orbitAngle += MathHelper.SmoothStep(0f, OrbitStep, shotTime / (float)(ShotInterval - 1));
            }
            else if (time >= (OrbitSteps + 1) * ShotInterval)
            {
                Projectile.Kill();
                return;
            }

            float aimAngle = orbitAngle + StartAngle;
            Vector2 direction = aimAngle.ToRotationVector2();
            Projectile.Center = bossCenter + direction * OrbitRadius;
            facingRight = direction.X >= 0f;
            barrelAngle = aimAngle + (facingRight ? -1f : 1f) * GoddessOfMemoryGunEffects.GetRecoilRotation(shotTime);

            if (shotTime == 0)
            {
                Vector2 muzzle = GetMuzzlePosition(aimAngle);
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), muzzle, direction * 9f,
                        ModContent.ProjectileType<GoddessOfMemoryShot>(), Projectile.damage, 0f, Main.myPlayer);
                }

                if (!Main.dedServ)
                {
                    SoundEngine.PlaySound(StarsAboveAudio.SFX_HuckleberryShoot, muzzle);
                }
            }

            if (!Main.dedServ)
            {
                Vector2 muzzle = GetMuzzlePosition(barrelAngle);
                if (shotTime == 2)
                {
                    SpawnSmoke(muzzle, barrelAngle.ToRotationVector2());
                }

                if (shotTime >= 10)
                {
                    Dust smoke = Dust.NewDustPerfect(muzzle, DustID.Smoke, new Vector2(Main.rand.NextFloat(-0.5f, 0.5f), -2f), 140, default, 1f);
                    smoke.noGravity = true;
                }
            }
        }

        private Vector2 GetMuzzlePosition(float angle)
        {
            return Projectile.Center + GetMuzzleOffset(angle, facingRight);
        }

        private static Vector2 GetMuzzleOffset(float angle, bool facingRight)
        {
            return new Vector2(20f, facingRight ? MuzzleHeight : -MuzzleHeight).RotatedBy(angle);
        }

        private void DrawShotTelegraph(int time)
        {
            int nextStep = time < 0 ? 0 : time / ShotInterval + 1;
            int timeUntilShot = nextStep * ShotInterval - time;
            if (nextStep > OrbitSteps || timeUntilShot > ShotInterval || (time >= 0 && timeUntilShot == ShotInterval))
            {
                return;
            }

            NPC boss = GetActiveBoss();
            if (boss == null)
            {
                return;
            }

            float aimAngle = StartAngle + nextStep * OrbitStep;
            Vector2 direction = aimAngle.ToRotationVector2();
            Vector2 muzzle = boss.Center + direction * OrbitRadius + GetMuzzleOffset(aimAngle, direction.X >= 0f);
            float charge = 1f - timeUntilShot / (float)ShotInterval;
            Effects.ThreadOfFateBeam.DrawRedIndicator(muzzle, muzzle + direction * TelegraphLength, charge);
        }

        private void SpawnSmoke(Vector2 muzzle, Vector2 direction)
        {
            for (int g = 0; g < 3; g++)
            {
                Gore smoke = Gore.NewGorePerfect(Projectile.GetSource_FromThis(),
                    muzzle + new Vector2(-16 + Main.rand.Next(-15, 15), -16 + Main.rand.Next(-15, 15)),
                    Vector2.Zero, Main.rand.Next(61, 64), 1f);
                smoke.scale = 1.5f;
                smoke.alpha = 210;
                smoke.velocity = direction;
            }

            for (int d = 0; d < 20; d++)
            {
                Vector2 velocity = direction.RotatedByRandom(MathHelper.ToRadians(6)) * Main.rand.NextFloat(1f, 22f);
                Dust dust = Dust.NewDustPerfect(muzzle, DustID.GemRuby, velocity, 150, default, 1.7f);
                dust.noGravity = true;
            }

            for (int side = -1; side <= 1; side += 2)
            {
                for (int d = 0; d < 10; d++)
                {
                    Vector2 velocity = direction.RotatedBy(side * MathHelper.PiOver2) * Main.rand.NextFloat(5f, 6f);
                    Dust dust = Dust.NewDustPerfect(muzzle, DustID.GemRuby, velocity, 150, default, 1f);
                    dust.noGravity = true;
                }
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            int time = (int)Projectile.ai[2] - 1;
            DrawShotTelegraph(time);
            if (time < 0)
            {
                return false;
            }

            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            SpriteEffects effects = facingRight ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            float rotation = facingRight ? barrelAngle : barrelAngle + MathHelper.Pi;
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Color.White,
                rotation, texture.Size() * 0.5f, Projectile.scale, effects, 0f);

            GoddessOfMemoryGunEffects.DrawMuzzleFlash(GetMuzzlePosition(barrelAngle), barrelAngle, shotTime);

            return false;
        }
    }
}
