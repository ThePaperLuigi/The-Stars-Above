using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.Graphics.Renderers;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Utilities;

namespace StarsAbove.Projectiles.Bosses.GoddessOfMemory
{
    public class TomeOfStormsLightning : ModProjectile
    {
        internal sealed class LightningParticle : IParticle
        {
            private readonly Vector2[] oldPos = new Vector2[ProjectileID.Sets.TrailCacheLength[ProjectileID.VortexLightning]];
            private readonly float angle;
            private readonly float speed;
            private Vector2 position;
            private Vector2 velocity;
            private float offset;
            private int frameCounter;
            private int timeLeft = 90;

            internal LightningParticle(Vector2 center, float angle, float speed)
            {
                position = center;
                velocity = angle.ToRotationVector2() * speed;
                this.angle = angle;
                this.speed = speed;
            }

            public bool ShouldBeRemovedFromRenderer => timeLeft <= 0;

            public void Update(ref ParticleRendererSettings settings)
            {
                for (int i = 0; i < 5; i++)
                {
                    if (frameCounter == 0)
                    {
                        Array.Copy(oldPos, 0, oldPos, 1, oldPos.Length - 1);
                        oldPos[0] = position;
                    }

                    Lighting.AddLight(position, new Vector3(0.7f, 0.1f, 0.15f));
                    frameCounter++;
                    if (frameCounter == 8)
                    {
                        frameCounter = 0;
                        for (int attempt = 0; attempt <= 100; attempt++)
                        {
                            Vector2 direction = (Main.rand.Next(100) / 100f * MathHelper.TwoPi).ToRotationVector2();
                            direction.Y = -Math.Abs(direction.Y);
                            float nextOffset = offset + direction.X * 10f * speed;
                            if (direction.Y > -0.02f || Math.Abs(nextOffset) > 40f)
                            {
                                continue;
                            }

                            offset = nextOffset;
                            velocity = direction.RotatedBy(angle + MathHelper.PiOver2) * speed;
                            break;
                        }
                    }

                    position += velocity;
                    if (frameCounter == 0)
                    {
                        Array.Copy(oldPos, 0, oldPos, 1, oldPos.Length - 1);
                        oldPos[0] = position;
                    }
                    timeLeft--;
                }
            }

            public void Draw(ref ParticleRendererSettings settings, SpriteBatch spriteBatch)
            {
                Vector2 viewPosition = Main.Camera.ScaledPosition;
                Vector2 viewSize = Main.Camera.ScaledSize;
                if (position.X < viewPosition.X - 180f || position.X > viewPosition.X + viewSize.X + 180f ||
                    position.Y < viewPosition.Y - 180f || position.Y > viewPosition.Y + viewSize.Y + 180f)
                {
                    return;
                }

                DrawBolt(spriteBatch, position + settings.AnchorPosition, oldPos, settings.AnchorPosition, 2.8f);
            }
        }

        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Levinstorm Axe");     //The English name of the projectile
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = ProjectileID.Sets.TrailCacheLength[ProjectileID.VortexLightning];    //The length of old position to be recorded
            ProjectileID.Sets.TrailingMode[Projectile.type] = 1;        //The recording mode
                                                                        //DrawOffsetX = 40;
                                                                        //DrawOriginOffsetY = 81;
        }

        public override void SetDefaults()
        {
            Projectile.width = 14;               //The width of projectile hitbox
            Projectile.height = 14;              //The height of projectile hitbox
            Projectile.aiStyle = 0;             //The ai style of the projectile, please reference the source code of Terraria
            Projectile.friendly = false;         //Can the projectile deal damage to enemies?
            Projectile.hostile = false;         //Can the projectile deal damage to the player?
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;           //How many monsters the projectile can penetrate. (OnTileCollide below also decrements penetrate for bounces as well)
            Projectile.timeLeft = 90;          //The live time for the projectile (60 = 1 second, so 600 is 10 seconds)
            Projectile.alpha = 255;             //The transparency of the projectile, 255 for completely transparent. (aiStyle 1 quickly fades the projectile in) Make sure to delete Projectile if you aren't using an aiStyle that fades in. You'll wonder why your projectile is invisible.
            Projectile.light = 0f;            //How much light emit around the projectile
            Projectile.ignoreWater = true;          //Does the projectile's speed be influenced by water?
            Projectile.tileCollide = false;          //Can the projectile collide with tiles?
            Projectile.extraUpdates = 4;            //Set to above 0 if you want the projectile to update multiple time in a frame

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.scale = 2.8f;
        }


        public override void AI()
        {
            if (Projectile.frameCounter == 0 || Projectile.oldPos[0] == Vector2.Zero)
            {
                for (int num8 = Projectile.oldPos.Length - 1; num8 > 0; num8--)
                {
                    Projectile.oldPos[num8] = Projectile.oldPos[num8 - 1];
                }
                Projectile.oldPos[0] = Projectile.position;
            }
            /*
			if (Projectile.localAI[1] < 1f)
			{
				Projectile.localAI[1] += 2f;
				Projectile.position += Projectile.velocity;
				Projectile.velocity = Vector2.Zero;
			}
			*/
            Projectile.frameCounter++;
            Lighting.AddLight(Projectile.Center, new Vector3(0.7f, 0.1f, 0.15f));
            if (Projectile.velocity == Vector2.Zero)
            {
                if (Projectile.frameCounter >= Projectile.extraUpdates * 2)
                {
                    Projectile.frameCounter = 0;
                    bool flag26 = true;
                    for (int num796 = 1; num796 < Projectile.oldPos.Length; num796++)
                    {
                        if (Projectile.oldPos[num796] != Projectile.oldPos[0])
                        {
                            flag26 = false;
                        }
                    }
                    if (flag26)
                    {
                        Projectile.Kill();
                        return;
                    }
                }
                if (Main.rand.Next(Projectile.extraUpdates) == 0 && Main.rand.Next(6) == 0)
                {
                    for (int num797 = 0; num797 < 2; num797++)
                    {
                        float num798 = Projectile.rotation + (Main.rand.Next(2) == 1 ? -1f : 1f) * ((float)Math.PI / 2f);
                        float num800 = (float)Main.rand.NextDouble() * 0.8f + 1f;
                        Vector2 vector61 = new Vector2((float)Math.Cos(num798) * num800, (float)Math.Sin(num798) * num800);
                        int num801 = Dust.NewDust(Projectile.Center, 0, 0, DustID.GemRuby, vector61.X, vector61.Y);
                        Main.dust[num801].noGravity = true;
                        Main.dust[num801].scale = 1.2f;
                    }
                    if (Main.rand.Next(5) == 0)
                    {
                        Vector2 value37 = Projectile.velocity.RotatedBy(1.5707963705062866) * ((float)Main.rand.NextDouble() - 0.5f) * Projectile.width;
                        int num802 = Dust.NewDust(Projectile.Center + value37 - Vector2.One * 4f, 8, 8, 31, 0f, 0f, 100, default, 1.5f);
                        Dust dust77 = Main.dust[num802];
                        Dust dust195 = dust77;
                        dust195.velocity *= 0.5f;
                        Main.dust[num802].velocity.Y = 0f - Math.Abs(Main.dust[num802].velocity.Y);
                    }
                }
            }
            else
            {
                if (Projectile.frameCounter < Projectile.extraUpdates * 2)
                {
                    return;
                }
                Projectile.frameCounter = 0;
                float num803 = Projectile.velocity.Length();
                UnifiedRandom unifiedRandom2 = new UnifiedRandom((int)Projectile.ai[1]);
                int num804 = 0;
                Vector2 spinningpoint7 = -Vector2.UnitY;
                while (true)
                {
                    int num805 = unifiedRandom2.Next();
                    Projectile.ai[1] = num805;
                    num805 %= 100;
                    float f2 = num805 / 100f * ((float)Math.PI * 2f);
                    Vector2 vector62 = f2.ToRotationVector2();
                    if (vector62.Y > 0f)
                    {
                        vector62.Y *= -1f;
                    }
                    bool flag27 = false;
                    if (vector62.Y > -0.02f)
                    {
                        flag27 = true;
                    }
                    if (vector62.X * (Projectile.extraUpdates + 1) * 2f * num803 + Projectile.localAI[0] > 40f)
                    {
                        flag27 = true;
                    }
                    if (vector62.X * (Projectile.extraUpdates + 1) * 2f * num803 + Projectile.localAI[0] < -40f)
                    {
                        flag27 = true;
                    }
                    if (flag27)
                    {
                        if (num804++ >= 100)
                        {
                            Projectile.velocity = Vector2.Zero;
                            break;
                        }
                        continue;
                    }
                    spinningpoint7 = vector62;
                    break;
                }
                if (!(Projectile.velocity != Vector2.Zero))
                {
                    return;
                }
                Projectile.localAI[0] += spinningpoint7.X * (Projectile.extraUpdates + 1) * 2f * num803;
                Projectile.velocity = spinningpoint7.RotatedBy(Projectile.ai[0] + (float)Math.PI / 2f) * num803;
                Projectile.rotation = Projectile.velocity.ToRotation() + (float)Math.PI / 2f;
                Main.rand.Next(4);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            //default(MedBlueTrail).Draw(Projectile);


            Vector2 offset = Projectile.Size / 2f + Vector2.UnitY * Projectile.gfxOffY - Main.screenPosition;
            Projectile.GetAlpha(lightColor);
            DrawBolt(Main.spriteBatch, Projectile.position + offset, Projectile.oldPos, offset, Projectile.scale);
            return true;
        }

        private static void DrawBolt(SpriteBatch spriteBatch, Vector2 end3, Vector2[] oldPos, Vector2 offset, float scale)
        {
            Texture2D value145 = TextureAssets.Extra[33].Value;
            Vector2 vector57 = new Vector2(scale) / 2f;
            for (int num360 = 0; num360 < 2; num360++)
            {
                const float num361 = -0.2f;
                if (num360 == 0)
                {
                    vector57 = new Vector2(scale) * (0.5f + num361);
                    DelegateMethods.c_1 = new Color(255, 20, 45, 0) * 0.5f; //This is the color of the lightning!
                }
                else
                {
                    vector57 = new Vector2(scale) * (0.3f + num361);
                    DelegateMethods.c_1 = new Color(255, 120, 136, 0) * 0.5f;
                }
                DelegateMethods.f_1 = 1f;
                for (int num362 = oldPos.Length - 1; num362 > 0; num362--)
                {
                    if (!(oldPos[num362] == Vector2.Zero))
                    {
                        Vector2 start3 = oldPos[num362] + offset;
                        Vector2 end4 = oldPos[num362 - 1] + offset;
                        Utils.DrawLaser(spriteBatch, value145, start3, end4, vector57, DelegateMethods.LightningLaserDraw);
                    }
                }
                if (oldPos[0] != Vector2.Zero)
                {
                    DelegateMethods.f_1 = 1f;
                    Vector2 start4 = oldPos[0] + offset;
                    Utils.DrawLaser(spriteBatch, value145, start4, end3, vector57, DelegateMethods.LightningLaserDraw);
                }
            }
        }
    }
}
