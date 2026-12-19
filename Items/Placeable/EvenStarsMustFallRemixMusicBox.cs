using Terraria.ModLoader;
using static Terraria.ModLoader.ModContent;
using Terraria.ID;
using StarsAbove.Items.Prisms;
using StarsAbove.Systems;

namespace StarsAbove.Items.Placeable
{
    public class EvenStarsMustFallRemixMusicBox : ModItem
	{
		public override void SetStaticDefaults()
		{
			// DisplayName.SetDefault("Music Box (Arbitration - 2nd Phase)");
			/* Tooltip.SetDefault("" +
				"'Second Warning (LoR ver.)' - Library of Ruina" +
				"\nComposed by Studio EIM"
				+ $"\n"); */
			Item.ResearchUnlockCount = 0;

			MusicLoader.AddMusicBox(Mod, MusicLoader.GetMusicSlot(Mod, "Sounds/Music/Boss/GoddessOfMemory/EvenStarsMustFallRemix"),
				ModContent.ItemType<EvenStarsMustFallRemixMusicBox>(),
				ModContent.TileType<Tiles.EvenStarsMustFallRemixMusicBox>());
		}

		public override void SetDefaults()
		{
			Item.useStyle = 1;
			Item.useTurn = true;
			Item.useAnimation = 15;
			Item.useTime = 10;
			Item.autoReuse = true;
			Item.consumable = true;
			Item.createTile = Mod.Find<ModTile>("EvenStarsMustFallRemixMusicBox").Type;
			Item.width = 24;
			Item.height = 24;
			Item.rare = ModContent.GetInstance<StellarSpoilsRarity>().Type; // Custom Rarity
			Item.value = 1;
			Item.accessory = true;
		}
	}

}
