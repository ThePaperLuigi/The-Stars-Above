
using Microsoft.Xna.Framework;
using StarsAbove.Projectiles.Generics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using static Terraria.ModLoader.ModContent;

namespace StarsAbove.Projectiles.Celestial.BlackSilence
{
    public class DurandalSlash2 : StarsAboveSword
    {
        public override string Texture => "StarsAbove/Projectiles/Celestial/BlackSilence/DurandalSlash2";
        public override bool UseRecoil => false;
        public override bool DoSpin => false;
        public override float BaseDistance => 78;
        public override Color BackDarkColor => new Color(106, 106, 106);
        public override Color MiddleMediumColor => new Color(196, 196, 196);
        public override Color FrontLightColor => new Color(255, 255, 255);
        public override bool CenterOnPlayer => true;
        public override bool Rotate45Degrees => false;
        public override float EffectScaleAdder => 1.3f;
        protected override float SwingDuration => 20f;
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Gloves of the Black Silence");     //The English name of the projectile
            Main.projFrames[Projectile.type] = 1;
        }

        public override void SetDefaults()
        {
            Projectile.width = 170;               //The width of projectile hitbox
            Projectile.height = 170;              //The height of projectile hitbox
            Projectile.friendly = true;         //Can the projectile deal damage to enemies?
            Projectile.hostile = false;         //Can the projectile deal damage to the player?
            Projectile.DamageType = GetInstance<Systems.CelestialDamageClass>();
            Projectile.penetrate = -1;           //How many monsters the projectile can penetrate. (OnTileCollide below also decrements penetrate for bounces as well)
            Projectile.timeLeft = 20;          //The live time for the projectile (60 = 1 second, so 600 is 10 seconds)
            Projectile.alpha = 0;             //The transparency of the projectile, 255 for completely transparent. (aiStyle 1 quickly fades the projectile in) Make sure to delete this if you aren't using an aiStyle that fades in. You'll wonder why your projectile is invisible.
            Projectile.light = 0.5f;            //How much light emit around the projectile
            Projectile.ignoreWater = true;          //Does the projectile's speed be influenced by water?
            Projectile.tileCollide = false;          //Can the projectile collide with tiles?
            Projectile.extraUpdates = 0;            //Set to above 0 if you want the projectile to update multiple time in a frame

            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }
        public override void PostAI()
        {
            Projectile.rotation -= MathHelper.PiOver2;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {

            for (int d = 0; d < 8; d++)
            {
                Dust.NewDust(target.Center, 0, 0, DustID.SilverFlame, Main.rand.NextFloat(-5, 5), Main.rand.NextFloat(-5, 5), 0, default, 1f);

            }

            Player player = Main.player[Projectile.owner];


        }


    }
}
