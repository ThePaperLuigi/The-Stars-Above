using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace StarsAbove.NPCs
{
    public class BossDummy : ModNPC
	{
		public override string Texture => "Terraria/Images/NPC_" + NPCID.EyeofCthulhu;

		public override void SetStaticDefaults() {
			// DisplayName.SetDefault("Dummy Enemy");
			Main.npcFrameCount[NPC.type] = Main.npcFrameCount[NPCID.EyeofCthulhu];
			NPCID.Sets.MPAllowedEnemies[NPC.type] = true;
			NPCID.Sets.BossHeadTextures[NPC.type] = NPCID.Sets.BossHeadTextures[NPCID.EyeofCthulhu];
			NPCID.Sets.NPCBestiaryDrawModifiers bestiaryData = new()
			{
				Hide = true // Hides this NPC from the bestiary
			};
			NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, bestiaryData);
		}
		public override void SetDefaults() {
			NPC.width = 18;
			NPC.height = 40;
			NPC.damage = 0;
			NPC.defense = 0;
			NPC.lifeMax = 500000;
			NPC.HitSound = SoundID.NPCHit1;
			NPC.DeathSound = SoundID.NPCDeath1;
			NPC.Opacity = 255f;
			NPC.timeLeft = 240;
			NPC.value = 0f;
			NPC.knockBackResist = 0f;
			NPC.boss = true;
			NPC.aiStyle = -1;
			NPC.noGravity = true;

			AnimationType = NPCID.EyeofCthulhu;
		}

		public override void HitEffect(NPC.HitInfo hit) {

		}
	}
}
