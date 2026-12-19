using Microsoft.Xna.Framework;
using StarsAbove.Projectiles.Generics;

namespace StarsAbove.Projectiles.Melee.KarlanTruesilver
{
    public class KarlanTruesilverSlashEffect : StarsAboveSwordEffect
    {
        public override string Texture => "StarsAbove/Projectiles/Generics/StarsAboveSwordEffect";
        public override bool? CanCutTiles() => false;

        public override void SetDefaults()
        {
            base.SetDefaults();
            scaleAdder = 0.45f;
            scaleMulti = 0.15f;
            backDarkColor = new Color(140, 140, 140);
            middleMediumColor = new Color(212, 212, 212);
            frontLightColor = new Color(255, 255, 255);
        }
    }
}
