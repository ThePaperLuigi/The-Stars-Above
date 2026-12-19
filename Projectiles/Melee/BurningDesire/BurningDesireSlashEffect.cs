using Microsoft.Xna.Framework;
using StarsAbove.Projectiles.Generics;

namespace StarsAbove.Projectiles.Melee.BurningDesire
{
    public class BurningDesireSlashEffect : StarsAboveSwordEffect
    {
        public override string Texture => "StarsAbove/Projectiles/Generics/StarsAboveSwordEffect";

        public override void SetDefaults()
        {
            base.SetDefaults();
            scaleAdder = 1.2f;
            backDarkColor = new Color(176, 11, 11);
            middleMediumColor = new Color(234, 69, 69);
            frontLightColor = new Color(255, 131, 131);
        }
    }
}
