
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ModLoader;

namespace StarsAbove.Projectiles.Magic.AegisDriver
{
    public class AegisDriverOn : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Aegis Driver");

        }

        public override void SetDefaults()
        {
            Projectile.width = 108;
            Projectile.height = 108;
            //projectile.aiStyle = 2;//2
            Projectile.penetrate = -1;
            Projectile.scale = 1f;
            Projectile.alpha = 0;
            Projectile.timeLeft = 35;
            Projectile.hide = true;
            Projectile.ownerHitCheck = false;
            Projectile.tileCollide = false;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
        }

        float rotationSpeed = 3.7f;
        float throwSpeed = 10f;
        // In here the AI uses this example, to make the code more organized and readable
        // Also showcased in ExampleJavelinProjectile.cs
        public float movementFactor // Change this value to alter how fast the spear moves
        {
            get => Projectile.ai[0];
            set => Projectile.ai[0] = value;
        }


        public override void AI()
        {



            // Since we access the owner player instance so much, it's useful to create a helper local variable for this
            // Sadly, Projectile/ModProjectile does not have its own
            Player projOwner = Main.player[Projectile.owner];
            // Here we set some of the projectile's owner properties, such as held item and itemtime, along with projectile direction and position based on the player
            Vector2 ownerMountedCenter = projOwner.RotatedRelativePoint(projOwner.MountedCenter, true);

            projOwner.heldProj = Projectile.whoAmI;
            projOwner.itemTime = projOwner.itemAnimation;
            Projectile.position.X = ownerMountedCenter.X - Projectile.width / 2;
            Projectile.position.Y = ownerMountedCenter.Y - Projectile.height / 2;
            // As long as the player isn't frozen, the spear can move
            if (!projOwner.frozen)
            {
                if (movementFactor == 0f) // When initially thrown out, the ai0 will be 0f
                {
                    movementFactor = 6f; // Make sure the spear moves forward when initially thrown out
                    Projectile.netUpdate = true; // Make sure to netUpdate this spear


                }
                movementFactor += throwSpeed;
                throwSpeed -= 0.6f;
                if (movementFactor < 0)
                {
                    movementFactor = 0;
                }
            }
            /*if (++projectile.frameCounter >= 2)
			{
				projectile.frameCounter = 0;
				if (++projectile.frame >= Main.projFrames[projectile.type])
				{
					projectile.frame = 10;
				}
			}*/
            // Change the spear position based off of the velocity and the movementFactor
            Projectile.position += Projectile.velocity * movementFactor;
            // When we reach the end of the animation, we can kill the spear projectile
            if (projOwner.itemAnimation == 1)
            {
                Projectile.Kill();
            }
            if (Projectile.spriteDirection == -1)
            {
                Projectile.rotation -= MathHelper.ToRadians(90f);
            }


            // These dusts are added later, for the 'ExampleMod' effect
            if (Main.rand.NextBool(3))
            {
                Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.height, Projectile.width, 204,
                    Projectile.velocity.X * .2f, Projectile.velocity.Y * .2f, 200, Scale: 1.2f);
                dust.shader = GameShaders.Armor.GetSecondaryShader(122, Main.LocalPlayer);

                dust.velocity += Projectile.velocity * 0.3f;
                dust.velocity *= 0.2f;
            }
            if (Main.rand.NextBool(4))
            {
                Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.height, Projectile.width, 204,
                    0, 0, 254, Scale: 0.3f);
                dust.shader = GameShaders.Armor.GetSecondaryShader(122, Main.LocalPlayer);
                dust.velocity += Projectile.velocity * 0.5f;
                dust.velocity *= 0.5f;
            }
            float rotationsPerSecond = rotationSpeed;
            rotationSpeed -= 0.1f;
            bool rotateClockwise = true;
            //The rotation is set here
            Projectile.rotation += (rotateClockwise ? 1 : -1) * MathHelper.ToRadians(rotationsPerSecond * 6f);
            if (Projectile.spriteDirection == -1)
            {
                Projectile.rotation -= MathHelper.ToRadians(90f);
            }

        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D slash = ModContent.Request<Texture2D>("StarsAbove/Projectiles/Generics/StarsAboveSwordEffect").Value;
            Rectangle frame = slash.Frame(1, 4);
            float angle = Projectile.rotation - (Projectile.spriteDirection < 0 ? 3f * MathHelper.PiOver4 : MathHelper.PiOver4);
            Vector2 origin = frame.Size() * 0.5f;
            Vector2 bladeSize = TextureAssets.Projectile[Projectile.type].Value.Size();
            Vector2 pivot = Projectile.position - Main.screenPosition + new Vector2(bladeSize.X * 0.5f, Projectile.height * 0.5f + Projectile.gfxOffY);
            SpriteEffects effects = Projectile.spriteDirection < 0 ? SpriteEffects.FlipVertically : SpriteEffects.None;
            float opacity = Utils.GetLerpValue(35f, 31f, Projectile.timeLeft, clamped: true) * Utils.GetLerpValue(0f, 4f, Projectile.timeLeft, clamped: true);
            float scale = bladeSize.Length() / frame.Width * Projectile.scale;
            Main.EntitySpriteDraw(slash, pivot, frame, new Color(176, 11, 11) * opacity, angle - Projectile.spriteDirection * MathHelper.PiOver4, origin, scale, effects, 0f);
            Main.EntitySpriteDraw(slash, pivot, frame, new Color(234, 69, 69) * opacity * 0.3f, angle, origin, scale, effects, 0f);
            Main.EntitySpriteDraw(slash, pivot, frame, new Color(255, 131, 131) * opacity * 0.5f, angle, origin, scale * 0.975f, effects, 0f);
            return true;
        }
    }

}
