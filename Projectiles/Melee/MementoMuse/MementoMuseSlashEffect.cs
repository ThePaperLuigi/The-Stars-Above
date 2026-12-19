using Microsoft.Xna.Framework;
using StarsAbove.Projectiles.Generics;

namespace StarsAbove.Projectiles.Melee.MementoMuse
{
    public class MementoMuseSlashEffect : StarsAboveSwordEffect
    {
        public override string Texture => "StarsAbove/Projectiles/Generics/StarsAboveSwordEffect";
        public override bool? CanCutTiles() => false;

        public override void SetDefaults()
        {
            base.SetDefaults();
            backDarkColor = new Color(73, 30, 122);
            middleMediumColor = new Color(152, 73, 213);
            frontLightColor = new Color(224, 177, 255);
        }
    }
}
