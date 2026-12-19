using Microsoft.Xna.Framework;
using StarsAbove.Projectiles.Generics;

namespace StarsAbove.Projectiles.Magic.VermillionDaemon
{
    public class VermillionDaemonSlashEffect : StarsAboveSwordEffect
    {
        public override string Texture => "StarsAbove/Projectiles/Generics/StarsAboveSwordEffect";

        public override void SetDefaults()
        {
            base.SetDefaults();
            scaleAdder = 1.2f;
            backDarkColor = new Color(203, 30, 30);
            middleMediumColor = new Color(223, 68, 68);
            frontLightColor = new Color(242, 122, 122);
        }
    }
}
