using Microsoft.Xna.Framework;
using StarsAbove.Buffs.Melee.SakuraVengeance;
using StarsAbove.Projectiles.Generics;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace StarsAbove.Projectiles.Melee.SakuraVengeance
{
    public class SakuraVengeanceSlashEffect : StarsAboveSwordEffect
    {
        public override string Texture => "StarsAbove/Projectiles/Generics/StarsAboveSwordEffect";

        public override void SetDefaults()
        {
            base.SetDefaults();
            scaleAdder = 1.2f;
            backDarkColor = new Color(170, 32, 97);
            middleMediumColor = new Color(244, 101, 168);
            frontLightColor = new Color(255, 188, 218);
        }

        public override void OnSpawn(IEntitySource source)
        {
            base.OnSpawn(source);
            if (source is not EntitySource_Parent { Entity: Projectile sword } || Main.player[sword.owner].HasBuff(ModContent.BuffType<ElementalChaos>()))
            {
                return;
            }

            if (sword.ModProjectile is SakuraSlashEarth1 or SakuraSlashEarth2)
            {
                backDarkColor = new Color(50, 117, 69);
                middleMediumColor = new Color(85, 177, 104);
                frontLightColor = new Color(170, 238, 173);
            }
            else if (sword.ModProjectile is SakuraSlashHeaven1 or SakuraSlashHeaven2)
            {
                backDarkColor = new Color(161, 165, 172);
                middleMediumColor = new Color(220, 223, 228);
                frontLightColor = Color.White;
            }
            else if (sword.ModProjectile is SakuraSlashCooling1 or SakuraSlashCooling2)
            {
                backDarkColor = new Color(86, 159, 188);
                middleMediumColor = new Color(138, 216, 230);
                frontLightColor = new Color(206, 244, 255);
            }
            else if (sword.ModProjectile is SakuraSlashVolcano1 or SakuraSlashVolcano2)
            {
                backDarkColor = new Color(176, 11, 11);
                middleMediumColor = new Color(234, 69, 69);
                frontLightColor = new Color(255, 131, 131);
            }
        }
    }
}
