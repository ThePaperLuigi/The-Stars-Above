using Microsoft.Xna.Framework;
using StarsAbove.Systems;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace StarsAbove.Tiles
{
    public class InvisibleWallTile : ModTile
	{
		public override void SetStaticDefaults() {
			Main.tileSolid[Type] = true;
			Main.tileMergeDirt[Type] = false;
			Main.tileBlockLight[Type] = true;
			Main.tileLighted[Type] = false;
			
		}
//Hardcode for Goddess of Memory bc I don't want to edit the structure again, draws dust on border
		public override void EmitParticles(int i, int j, Tile tile, short tileFrameX, short tileFrameY, Color tileLight, bool visible)
		{
			if (!GoddessOfMemoryArenaSystem.IsFinalArena || !tile.HasUnactuatedTile || !WorldGen.InWorld(i, j, 1))
			{
				return;
			}

			Player player = Main.LocalPlayer;
			Vector2 center = new Point(i, j).ToWorldCoordinates();
			Vector2 towardPlayer = player.Center - center;
			if (!player.active || player.dead || player.ghost || towardPlayer.LengthSquared() > 650f * 650f || !Main.rand.NextBool(3))
			{
				return;
			}

			for (int axis = 0; axis < 2; axis++)
			{
				int offsetX = axis == 0 ? (towardPlayer.X > 0f).ToDirectionInt() : 0;
				int offsetY = axis == 1 ? (towardPlayer.Y > 0f).ToDirectionInt() : 0;
				Vector2 normal = new Vector2(offsetX, offsetY);
				if (Vector2.Dot(towardPlayer, normal) <= 0f || WorldGen.SolidTile(i + offsetX, j + offsetY))
				{
					continue;
				}

				Vector2 tangent = new Vector2(-normal.Y, normal.X);
				for (int particle = 0; particle < 3; particle++)
				{
					Vector2 position = center + normal * 9f + tangent * Main.rand.NextFloat(-8f, 8f);
					Dust dust = Dust.NewDustPerfect(position, DustID.GemRuby, normal * Main.rand.NextFloat(0.25f, 0.75f),
						30, default, Main.rand.NextFloat(0.7f, 1.1f));
					dust.noGravity = true;
				}
			}
		}
	}
}
