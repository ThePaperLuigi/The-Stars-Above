using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ModLoader;

namespace StarsAbove.Projectiles.Bosses.GoddessOfMemory
{
    internal static class GoddessOfMemoryGunEffects
    {
        internal static float GetRecoilRotation(int shotTime)
        {
            return shotTime < 0 ? 0f : MathHelper.SmoothStep(MathHelper.ToRadians(30f), 0f, shotTime / 12f);
        }

        internal static void DrawMuzzleFlash(Vector2 muzzle, float aimAngle, int shotTime)
        {
            if (shotTime < 0)
            {
                return;
            }

            float opacity = 1f - shotTime * 0.07f;
            if (opacity <= 0f)
            {
                return;
            }

            Texture2D flash = ModContent.Request<Texture2D>("StarsAbove/Projectiles/Bosses/GoddessOfMemory/GoddessOfMemoryGunFlash").Value;
            Main.EntitySpriteDraw(flash, muzzle - Main.screenPosition, null, Color.White * opacity,
                aimAngle, new Vector2(79f, 29f), 0.8f, SpriteEffects.None, 0f);
        }
    }
}
