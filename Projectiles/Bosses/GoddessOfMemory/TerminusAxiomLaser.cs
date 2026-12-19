using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace StarsAbove.Projectiles.Bosses.GoddessOfMemory
{
    public class TerminusAxiomLaser : ModProjectile
    {
        internal const int BeamLength = 2200;
        internal const int FireDuration = 90;
        private Projectile cannon;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.DrawScreenCheckFluff[Projectile.type] = BeamLength + 50;
        }

        public override void SetDefaults()
        {
            Projectile.width = 4;
            Projectile.height = 4;
            Projectile.aiStyle = -1;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = FireDuration;
        }

        public override bool ShouldUpdatePosition() => false;

        private bool IsCannon(Projectile candidate)
        {
            return candidate != null && candidate.active && candidate.owner == Projectile.owner &&
                candidate.identity == (int)Projectile.ai[0] && candidate.ModProjectile is TerminusAxiomLaserCannon;
        }

        public override void AI()
        {
            if (!IsCannon(cannon))
            {
                cannon = null;
                foreach (Projectile candidate in Main.ActiveProjectiles)
                {
                    if (IsCannon(candidate))
                    {
                        cannon = candidate;
                        break;
                    }
                }
            }

            if (cannon == null)
            {
                Projectile.hostile = false;
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    Projectile.Kill();
                }

                return;
            }

            TerminusAxiomLaserCannon weapon = (TerminusAxiomLaserCannon)cannon.ModProjectile;
            Projectile.Center = weapon.Muzzle;
            Projectile.velocity = weapon.BeamDirection;
            Projectile.hostile = true;
            if (weapon is TerminusAxiomBeamLaserCannon)
            {
                Projectile.timeLeft = 2;
            }

            if (!Main.dedServ)
            {
                SpawnDusts();
                CastLights();
            }
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float point = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center,
                Projectile.Center + Projectile.velocity * BeamLength, 22f, ref point);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (Projectile.hostile)
            {
                Main.spriteBatch.End();
                Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Additive, SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);

                //ArmorShaderData data = GameShaders.Armor.GetSecondaryShader((byte)GameShaders.Armor.GetShaderIdFromItemId(ItemID.StardustDye), Main.LocalPlayer);
                //data.Apply(null);
                DrawLaser(Main.spriteBatch, TextureAssets.Projectile[Projectile.type].Value, Projectile.Center, Projectile.velocity);

                Main.spriteBatch.End();
                Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
            }
            return false;
        }

        // The core function of drawing a laser
        private void DrawLaser(SpriteBatch spriteBatch, Texture2D texture, Vector2 start, Vector2 unit)
        {
            float rotation = unit.ToRotation() - MathHelper.PiOver2;
            const int step = 10;

            // Draws the laser 'body'
            for (int distance = step; distance < BeamLength; distance += step)
            {
                Vector2 origin = start + distance * unit;
                spriteBatch.Draw(texture, origin - Main.screenPosition,
                    //36 is the width of the laser!
                    new Rectangle(0, 26, 36, 26), Color.White, rotation, new Vector2(18f, 13f), 1f, SpriteEffects.None, 0f);
            }

            // Draws the laser 'tail'
            spriteBatch.Draw(texture, start - Main.screenPosition,
                new Rectangle(0, 0, 36, 26), Color.White, rotation, new Vector2(18f, 13f), 1f, SpriteEffects.None, 0f);

            // Draws the laser 'head'
            spriteBatch.Draw(texture, start + unit * BeamLength - Main.screenPosition,
                new Rectangle(0, 52, 36, 26), Color.White, rotation, new Vector2(18f, 13f), 1f, SpriteEffects.None, 0f);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            if (Main.dedServ)
            {
                return;
            }

            float dustAmount = 4f;
            float randomConstant = MathHelper.ToRadians(Main.rand.Next(0, 360));
            for (int i = 0; i < dustAmount; i++)
            {
                Vector2 spinningpoint5 = Vector2.UnitX * 0f;
                spinningpoint5 += -Vector2.UnitY.RotatedBy(i * ((float)Math.PI * 2f / dustAmount)) * new Vector2(35f, 1f);
                spinningpoint5 = spinningpoint5.RotatedBy(target.velocity.ToRotation() + randomConstant);
                int dust = Dust.NewDust(target.Center, 0, 0, DustID.LifeDrain);
                Main.dust[dust].scale = 1.5f;
                Main.dust[dust].noGravity = true;
                Main.dust[dust].position = target.Center + spinningpoint5;
                Main.dust[dust].velocity = target.velocity * 0f + spinningpoint5.SafeNormalize(Vector2.UnitY) * 3f;
            }
            for (int i = 0; i < dustAmount; i++)
            {
                Vector2 spinningpoint5 = Vector2.UnitX * 0f;
                spinningpoint5 += -Vector2.UnitY.RotatedBy(i * ((float)Math.PI * 2f / dustAmount)) * new Vector2(35f, 1f);
                spinningpoint5 = spinningpoint5.RotatedBy(target.velocity.ToRotation() + randomConstant + MathHelper.ToRadians(90));
                int dust = Dust.NewDust(target.Center, 0, 0, DustID.LifeDrain);
                Main.dust[dust].scale = 1.5f;
                Main.dust[dust].noGravity = true;
                Main.dust[dust].position = target.Center + spinningpoint5;
                Main.dust[dust].velocity = target.velocity * 0f + spinningpoint5.SafeNormalize(Vector2.UnitY) * 3f;
            }
        }

        private void SpawnDusts()
        {
            Vector2 dustPos = Projectile.Center + Projectile.velocity * BeamLength;

            for (int i = 0; i < 2; ++i)
            {
                float num1 = Projectile.velocity.ToRotation() + (Main.rand.Next(2) == 1 ? -1.0f : 1.0f) * 1.57f;
                float num2 = (float)(Main.rand.NextDouble() * 0.8f + 1.0f);
                Vector2 dustVel = new Vector2((float)Math.Cos(num1) * num2, (float)Math.Sin(num1) * num2);
                Dust dust = Main.dust[Dust.NewDust(dustPos, 0, 0, DustID.LifeDrain, dustVel.X, dustVel.Y)];
                dust.noGravity = true;
                dust.scale = 1.2f;
            }
            for (int d = 0; d < 10; d++)
            {
                Vector2 perturbedSpeed = Projectile.velocity.RotatedByRandom(MathHelper.ToRadians(23));
                float scale = 22f - Main.rand.NextFloat() * 21f;
                perturbedSpeed *= scale;
                int dustIndex = Dust.NewDust(Projectile.Center, 0, 0, DustID.LifeDrain, perturbedSpeed.X, perturbedSpeed.Y, 150, default, 1.7f);
                Main.dust[dustIndex].noGravity = true;
            }
            for (int d = 0; d < 30; d++)
            {
                Vector2 perturbedSpeed = Projectile.velocity.RotatedByRandom(MathHelper.ToRadians(120));
                float scale = 4f - Main.rand.NextFloat() * 3f;
                perturbedSpeed *= -scale;
                int dustIndex = Dust.NewDust(Projectile.Center, 0, 0, DustID.LifeDrain, perturbedSpeed.X, perturbedSpeed.Y, 150, default, 0.7f);
                Main.dust[dustIndex].noGravity = true;
            }
            for (int d = 0; d < 10; d++)
            {
                Vector2 perturbedSpeed = Projectile.velocity.RotatedBy(MathHelper.ToRadians(50));
                float scale = 8f - Main.rand.NextFloat() * 3f;
                perturbedSpeed *= -scale;
                int dustIndex = Dust.NewDust(Projectile.Center, 0, 0, DustID.LifeDrain, perturbedSpeed.X, perturbedSpeed.Y, 150, default, 0.8f);
                Main.dust[dustIndex].noGravity = true;
            }
            for (int d = 0; d < 10; d++)
            {
                Vector2 perturbedSpeed = Projectile.velocity.RotatedBy(MathHelper.ToRadians(-50));
                float scale = 8f - Main.rand.NextFloat() * 3f;
                perturbedSpeed *= -scale;
                int dustIndex = Dust.NewDust(Projectile.Center, 0, 0, DustID.LifeDrain, perturbedSpeed.X, perturbedSpeed.Y, 150, default, 0.8f);
                Main.dust[dustIndex].noGravity = true;
            }
            for (int d = 0; d < 20; d++)
            {
                Vector2 perturbedSpeed = Projectile.velocity.RotatedByRandom(MathHelper.ToRadians(2));
                float scale = 102f - Main.rand.NextFloat() * 101f;
                perturbedSpeed *= scale;
                int dustIndex = Dust.NewDust(Projectile.Center, 0, 0, DustID.LifeDrain, perturbedSpeed.X, perturbedSpeed.Y, 150, default, 2f);
                Main.dust[dustIndex].noGravity = true;
            }
            for (int d = 0; d < 10; d++)
            {
                Vector2 perturbedSpeed = Projectile.velocity.RotatedBy(MathHelper.ToRadians(80));
                float scale = 8f - Main.rand.NextFloat() * 1f;
                perturbedSpeed *= scale;
                int dustIndex = Dust.NewDust(Projectile.Center, 0, 0, DustID.LifeDrain, perturbedSpeed.X, perturbedSpeed.Y, 150, default, 1f);
                Main.dust[dustIndex].noGravity = true;
            }
            for (int d = 0; d < 10; d++)
            {
                Vector2 perturbedSpeed = Projectile.velocity.RotatedBy(MathHelper.ToRadians(-80));
                float scale = 8f - Main.rand.NextFloat() * 1f;
                perturbedSpeed *= scale;
                int dustIndex = Dust.NewDust(Projectile.Center, 0, 0, DustID.LifeDrain, perturbedSpeed.X, perturbedSpeed.Y, 150, default, 1f);
                Main.dust[dustIndex].noGravity = true;
            }
        }

        private void CastLights()
        {
            // Cast a light along the line of the laser
            DelegateMethods.v3_1 = new Vector3(0.8f, 0.8f, 1f);
            Utils.PlotTileLine(Projectile.Center, Projectile.Center + Projectile.velocity * BeamLength, 26, DelegateMethods.CastLight);
        }
    }
}
