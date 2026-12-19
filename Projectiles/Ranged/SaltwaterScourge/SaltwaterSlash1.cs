using Microsoft.Xna.Framework;
using StarsAbove.Projectiles.Generics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace StarsAbove.Projectiles.Ranged.SaltwaterScourge
{
    public class SaltwaterSlash1 : StarsAboveSword
    {
        public override string Texture => "StarsAbove/Projectiles/Ranged/SaltwaterScourge/SaltwaterSlash1";
        public override bool UseRecoil => false;
        public override bool DoSpin => false;
        public override float BaseDistance => 48;
        public override Color BackDarkColor => new Color(175, 122, 15);
        public override Color MiddleMediumColor => new Color(255, 203, 48);
        public override Color FrontLightColor => new Color(255, 248, 159);
        public override bool CenterOnPlayer => true;
        public override bool Rotate45Degrees => false;
        public override float EffectScaleAdder => 0.85f;
        protected override float SwingDuration => 18f;
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Saltwater Scourge");     //The English name of the projectile
            Main.projFrames[Projectile.type] = 1;
        }

        public override void SetDefaults()
        {
            Projectile.width = 170;               //The width of projectile hitbox
            Projectile.height = 170;              //The height of projectile hitbox
            Projectile.friendly = true;         //Can the projectile deal damage to enemies?
            Projectile.hostile = false;         //Can the projectile deal damage to the player?
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = -1;           //How many monsters the projectile can penetrate. (OnTileCollide below also decrements penetrate for bounces as well)
            Projectile.timeLeft = 18;          //The live time for the projectile (60 = 1 second, so 600 is 10 seconds)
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
            Projectile.rotation += MathHelper.PiOver2;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            for (int d = 0; d < 8; d++)
            {
                Dust.NewDust(target.Center, 0, 0, 219, Main.rand.NextFloat(-5, 5), Main.rand.NextFloat(-5, 5), 150, default, 0.4f);

            }
            Player player = Main.player[Projectile.owner];

            target.AddBuff(BuffID.OnFire, 120);
            player.AddBuff(BuffID.Swiftness, 240);

            if (!target.active)
            {
                int k = Item.NewItem(target.GetSource_DropAsItem(), (int)target.position.X, (int)target.position.Y, target.width, target.height, ItemID.SilverCoin, 15, false);
                if (Main.netMode == 1)
                {
                    NetMessage.SendData(21, -1, -1, null, k, 1f);
                }
            }


        }


    }
}
