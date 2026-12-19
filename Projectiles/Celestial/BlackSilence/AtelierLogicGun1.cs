using StarsAbove.Projectiles.Generics;
using Terraria;
using Terraria.ModLoader;

namespace StarsAbove.Projectiles.Celestial.BlackSilence
{
    public class AtelierLogicGun1 : StarsAboveGun
    {
        public override string Texture => "StarsAbove/Projectiles/Celestial/BlackSilence/AtelierLogicGun1";
        public override string TextureFlash => "StarsAbove/Projectiles/Celestial/BlackSilence/AtelierLogicGun1Flash";
        //Use the extra recoil/reload code.
        public override bool UseRecoil => false;
        //The dust that appears from the barrel after shooting.
        public override int SmokeDustID => Terraria.ID.DustID.Smoke;

        //The dust that fires from the barrel after shooting.
        public override int FlashDustID => Terraria.ID.DustID.GemDiamond;
        //The distance the gun's muzzle is relative to the player. Remember this also is influenced by base distance.
        public override int MuzzleDistance => 33;
        //The distance the gun is relative to the player.
        public override float BaseDistance => 20;
        public override int StartingState => 0;
        public override bool KillOnIdle => true;
        public override int ScreenShakeTime => 100; //100 is disabled
        public override float ScaleModifier => 0.7f;
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Gloves of the Black Silence");
            Main.projFrames[Projectile.type] = 1;
        }

        public override void SetDefaults()
        {

            AIType = 0;

            Projectile.width = 40;
            Projectile.height = 40;
            Projectile.minion = false;
            Projectile.minionSlots = 0f;
            Projectile.penetrate = -1;
            Projectile.hide = false;
            Projectile.alpha = 0;
            Projectile.netImportant = true;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;

            //DrawOriginOffsetY = -60;
        }
        public override void PostAI()
        {
            Main.player[Projectile.owner].SetCompositeArmBack(false, Player.CompositeArmStretchAmount.Full, 0f);
        }
    }
}
