using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Audio;
using System;
using StarsAbove.Systems;

namespace StarsAbove.Projectiles.Summon.HollowheartAlbion
{
    public class ArondightBeam : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Hollowheart Albion");     //The English name of the projectile
            ProjectileID.Sets.MinionShot[Projectile.type] = true;
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 15;    //The length of old position to be recorded
            ProjectileID.Sets.TrailingMode[Projectile.type] = 0;        //The recording mode
        }

        public override void SetDefaults()
        {
            Projectile.DamageType = DamageClass.Summon;
            Projectile.width = 54;               //The width of projectile hitbox
            Projectile.height = 60;              //The height of projectile hitbox
            Projectile.aiStyle = 1;             //The ai style of the projectile, please reference the source code of Terraria
            Projectile.friendly = true;         //Can the projectile deal damage to enemies?
            Projectile.hostile = false;         //Can the projectile deal damage to the player?
            Projectile.minion = false;           //Is the projectile shoot by a ranged weapon?
            Projectile.penetrate = 1;           //How many monsters the projectile can penetrate. (OnTileCollide below also decrements penetrate for bounces as well)
            Projectile.timeLeft = 600;          //The live time for the projectile (60 = 1 second, so 600 is 10 seconds)
            Projectile.alpha = 255;             //The transparency of the projectile, 255 for completely transparent. (aiStyle 1 quickly fades the projectile in) Make sure to delete this if you aren't using an aiStyle that fades in. You'll wonder why your projectile is invisible.
            Projectile.light = 0.5f;            //How much light emit around the projectile
            Projectile.ignoreWater = true;          //Does the projectile's speed be influenced by water?
            Projectile.tileCollide = false;          //Can the projectile collide with tiles?
            Projectile.extraUpdates = 1;            //Set to above 0 if you want the projectile to update multiple time in a frame
            AIType = ProjectileID.Bullet;           //Act exactly like default Bullet
            Projectile.netImportant = true;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            //If collide with tile, reduce the penetrate.
            //So the projectile can reflect at most 5 times
            Projectile.penetrate--;
            if (Projectile.penetrate <= 0)
            {
                Projectile.Kill();
            }
            else
            {
                Collision.HitTiles(Projectile.position + Projectile.velocity, Projectile.velocity, Projectile.width, Projectile.height);
                SoundEngine.PlaySound(SoundID.Item10, Projectile.position);
                if (Projectile.velocity.X != oldVelocity.X)
                {
                    Projectile.velocity.X = -oldVelocity.X;
                }
                if (Projectile.velocity.Y != oldVelocity.Y)
                {
                    Projectile.velocity.Y = -oldVelocity.Y;
                }
            }
            return false;
        }
        bool firstSpawn = true;
        public override void AI()
        {
            if (firstSpawn && !Main.dedServ)
            {
                firstSpawn = false;
                float rotation = (-Projectile.velocity).ToRotation();
                for (int d = 0; d < 25; d++)
                {
                    float Speed2 = Main.rand.NextFloat(10, 18);  //projectile speed
                    Vector2 perturbedSpeed = new Vector2((float)((Math.Cos(rotation) * Speed2) * -1), (float)((Math.Sin(rotation) * Speed2) * -1)).RotatedByRandom(MathHelper.ToRadians(15)); // 30 degree spread.
                    int dustIndex = Dust.NewDust(Projectile.Center, 0, 0, 221, perturbedSpeed.X, perturbedSpeed.Y, 150, default(Color), 1f);
                    Main.dust[dustIndex].noGravity = true;
                }
                for (int d = 0; d < 45; d++)
                {
                    float Speed3 = Main.rand.NextFloat(8, 14);  //projectile speed
                    Vector2 perturbedSpeed = new Vector2((float)((Math.Cos(rotation) * Speed3) * -1), (float)((Math.Sin(rotation) * Speed3) * -1)).RotatedByRandom(MathHelper.ToRadians(30)); // 30 degree spread.
                    int dustIndex = Dust.NewDust(Projectile.Center, 0, 0, 88, perturbedSpeed.X, perturbedSpeed.Y, 150, default(Color), 2f);
                    Main.dust[dustIndex].noGravity = true;
                }
                //Projectile.NewProjectile(player.GetSource_ItemUse(player.HeldItem),vector8.X, vector8.Y, (float)((Math.Cos(rotation) * Speed) * -1), (float)((Math.Sin(rotation) * Speed) * -1), type, damage, 0f, 0);
                SoundEngine.PlaySound(StarsAboveAudio.SFX_AlbionBlast, Main.player[Projectile.owner].Center);
            }
            Projectile.netUpdate = true;
            for (int d = 0; d < 2; d++)
            {

                Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.height, Projectile.width, 221,
                    Projectile.velocity.X * .2f, Projectile.velocity.Y * .2f, 200, new Color(0, 42, 255), Scale: 1.2f);
                dust.noGravity = true;

                dust.velocity += Projectile.velocity * 0.3f;
                dust.velocity *= 0.2f;

                Dust dust2 = Dust.NewDustDirect(Projectile.position, Projectile.height, Projectile.width, 221,
                    0, 0, 254, new Color(0, 42, 255), Scale: 0.3f);
                dust2.noGravity = true;
                dust2.velocity += Projectile.velocity * 0.5f;
                dust2.velocity *= 0.5f;
            }
            base.AI();
        }

        public override bool PreDraw(ref Color lightColor)
        {
            //Redraw the projectile with the color not influenced by light
            Vector2 drawOrigin = new Vector2(TextureAssets.Projectile[Projectile.type].Width() * 0.5f, Projectile.height * 0.5f);
            for (int k = 0; k < Projectile.oldPos.Length; k++)
            {
                Vector2 drawPos = Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, Projectile.gfxOffY);
                Color color = Projectile.GetAlpha(lightColor) * ((Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
                Main.EntitySpriteDraw((Texture2D)TextureAssets.Projectile[Projectile.type], drawPos, null, color, Projectile.rotation, drawOrigin, Projectile.scale, SpriteEffects.None, 0);
            }
            return true;
        }

        public override void OnKill(int timeLeft)
        {
            // This code and the similar code above in OnTileCollide spawn dust from the tiles collided with. SoundID.Item10 is the bounce sound you hear.
            Collision.HitTiles(Projectile.position + Projectile.velocity, Projectile.velocity, Projectile.width, Projectile.height);
            SoundEngine.PlaySound(SoundID.Item10, Projectile.position);
        }
    }
}
