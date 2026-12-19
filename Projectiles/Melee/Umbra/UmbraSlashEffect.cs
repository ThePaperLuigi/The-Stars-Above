using Microsoft.Xna.Framework;
using StarsAbove.Projectiles.Generics;

namespace StarsAbove.Projectiles.Melee.Umbra
{
    public class UmbraSlashEffect : StarsAboveSwordEffect
    {
        public override string Texture => "StarsAbove/Projectiles/Generics/StarsAboveSwordEffect";

        public override void SetDefaults()
        {
            base.SetDefaults();
            scaleAdder = 1.2f;
            backDarkColor = new Color(134, 57, 207);
            middleMediumColor = new Color(191, 118, 222);
            frontLightColor = new Color(228, 184, 247);
        }
    }
}
