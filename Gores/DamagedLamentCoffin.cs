using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace StarsAbove.Gores
{
    public class DamagedLamentCoffin : ModGore
    {
        public override void SetStaticDefaults()
        {
            GoreID.Sets.DrawBehind[Type] = true;
        }

        public override bool Update(Gore gore)
        {
        //A
            if (gore.sticky)
            {
                Point tile = gore.position.ToTileCoordinates();
                if (!WorldGen.InWorld(tile.X, tile.Y) || Main.tile[tile.X, tile.Y] == null)
                {
                    gore.active = false;
                    return false;
                }

                float speed = gore.velocity.Length();
                if (speed > 32f)
                {
                    gore.velocity *= 32f / speed;
                }
            }

            gore.velocity.Y += 0.2f;
            gore.rotation += gore.velocity.X * 0.05f;
            if (gore.sticky)
            {
                int width = Math.Max(1, (int)(gore.Width * 0.5f));
                int height = Math.Max(1, (int)(gore.Height * 0.5f));
                Vector2 collisionPosition = gore.position + new Vector2(gore.Width * 0.25f, 0f);
                gore.velocity = Collision.TileCollision(collisionPosition, gore.velocity, width, height);
                if (gore.velocity.Y == 0f)
                {
                    gore.velocity.X *= 0.97f;
                    if (Math.Abs(gore.velocity.X) < 0.01f)
                    {
                        gore.velocity.X = 0f;
                    }
                }

                if (gore.timeLeft > 0)
                {
                    gore.timeLeft -= GoreID.Sets.DisappearSpeed[gore.type];
                }
                else
                {
                    gore.alpha += GoreID.Sets.DisappearSpeedAlpha[gore.type];
                }
            }
            else
            {
                gore.alpha += 2 * GoreID.Sets.DisappearSpeedAlpha[gore.type];
            }

            gore.position += gore.velocity;
            if (gore.alpha >= 255)
            {
                gore.active = false;
            }
            return false;
        }
    }
}
