using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace StarsAbove.Items.Consumables
{
    public class DummyEnemySpawner : ModItem
	{
		public override void SetStaticDefaults() {
			ItemID.Sets.SortingPriorityBossSpawns[Item.type] = 13; // This helps sort inventory know this is a boss summoning item.
		}

		public override void SetDefaults() {
			Item.width = 20;
			Item.height = 20;
			Item.maxStack = 1;
			Item.rare = ItemRarityID.Red;
			Item.useAnimation = 45;
			Item.useTime = 45;
			Item.useStyle = ItemUseStyleID.HoldUp;
			Item.UseSound = SoundID.Item44;
			Item.consumable = false;
			Item.ResearchUnlockCount = 0;
		}

		public override bool? UseItem(Player player) {
			if (player.whoAmI == Main.myPlayer && Main.netMode == NetmodeID.SinglePlayer)
			{
				int type = ModContent.NPCType<NPCs.DummyEnemy>();
				Vector2 position = Main.MouseWorld;
				int npcIndex = NPC.NewNPC(player.GetSource_ItemUse(Item), (int)position.X, (int)position.Y, type, Target: player.whoAmI);
				if (npcIndex >= 0 && npcIndex < Main.maxNPCs)
				{
					Main.npc[npcIndex].Center = position;
				}
			}

			return true;
		}
	}
}
