using Terraria;
using Terraria.ModLoader;
using Terraria.Graphics.Effects;
using StarsAbove.Systems;

namespace StarsAbove.SceneEffects
{
    public class EverlastingLightMonolith : ModSceneEffect
	{
        public override bool IsSceneEffectActive(Player player)
        {
            if(player.GetModPlayer<StarsAbovePlayer>().lightMonolith)
            {
                return true;
            }
            else
            {
                

                return false;
            }
            
            return false;
        }
        public override void SpecialVisuals(Player player, bool isActive)
        {
            if(isActive)
            {
                SkyManager.Instance.Activate("StarsAbove:EverlastingLight");

            }
            else
            {
                SkyManager.Instance.Deactivate("StarsAbove:EverlastingLight");
            }
            

        }
        

		public override int Music => ModContent.GetInstance<StarsAboveConfigClient>().LegacyWarriorOfLight
			? MusicLoader.GetMusicSlot(Mod, "Sounds/Music/EverlastingLight")
			: Terraria.ID.MusicID.OtherworldlyUGHallow;
        public override SceneEffectPriority Priority => SceneEffectPriority.BiomeLow;


    }
}
