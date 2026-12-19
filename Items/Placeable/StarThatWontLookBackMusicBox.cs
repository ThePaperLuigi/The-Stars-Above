using Terraria.ModLoader;
using static Terraria.ModLoader.ModContent;
using Terraria.ID;
using StarsAbove.Items.Materials;
using StarsAbove.Systems;

namespace StarsAbove.Items.Placeable
{
	public class StarThatWontLookBackMusicBox : ModItem
	{
		public override void SetStaticDefaults()
		{
			// DisplayName.SetDefault("Music Box (Everlasting Light)");
			/* Tooltip.SetDefault("" +
				"'Unmatching Pieces' - FFXIV Shadowbringers OST" +
				"\nComposed by Masayoshi Soken"
				+ $"\n"); */
			Item.ResearchUnlockCount = 0;

			MusicLoader.AddMusicBox(Mod, MusicLoader.GetMusicSlot(Mod, "Sounds/Music/Boss/GoddessOfMemory/StarThatWontLookBack"),
				ModContent.ItemType<StarThatWontLookBackMusicBox>(),
				ModContent.TileType<Tiles.StarThatWontLookBackMusicBox>());
		}

		public override void SetDefaults()
		{
			Item.useStyle = 1;
			Item.useTurn = true;
			Item.useAnimation = 15;
			Item.useTime = 10;
			Item.autoReuse = true;
			Item.consumable = true;
			Item.createTile = Mod.Find<ModTile>("StarThatWontLookBackMusicBox").Type;
			Item.width = 24;
			Item.height = 24;
			Item.rare = ModContent.GetInstance<StellarSpoilsRarity>().Type; // Custom Rarity
			Item.value = 1;
			Item.accessory = true;
		}
	}

}
