using Microsoft.Xna.Framework;
using StarsAbove.NPCs.GoddessOfMemory;
using StarsAbove.SceneEffects.CustomSkies;
using Terraria;
using Terraria.Graphics.Effects;
using Terraria.Graphics.Light;
using Terraria.ModLoader;

namespace StarsAbove.Systems
{
    public class GoddessOfMemorySky : ModSystem
    {
        private const string SkyKey = "StarsAbove:GoddessOfMemoryCelestial";
        private bool isActive;

        public override void Load()
        {
            if (!Main.dedServ)
            {
                SkyManager.Instance[SkyKey] = new GoddessOfMemoryCelestialSky();
                On_TileLightScanner.GetTileLight += ApplyMinimumLight;
            }
        }

        public override void PostUpdateEverything()
        {
            if (Main.dedServ)
            {
                return;
            }

            bool shouldBeActive = !Main.gameMenu && NPC.AnyNPCs(ModContent.NPCType<GoddessOfMemoryBoss>());
            if (shouldBeActive == isActive)
            {
                return;
            }

            isActive = shouldBeActive;
            if (isActive)
            {
                SkyManager.Instance.Activate(SkyKey);
            }
            else
            {
                SkyManager.Instance.Deactivate(SkyKey);
            }
        }

        private void ResetSky()
        {
            isActive = false;
            if (!Main.dedServ)
            {
                SkyManager.Instance[SkyKey]?.Reset();
            }
        }

        private void ApplyMinimumLight(On_TileLightScanner.orig_GetTileLight orig, TileLightScanner self, int x, int y, out Vector3 outputColor)
        {
            orig(self, x, y, out outputColor);
            if (GoddessOfMemoryArenaSystem.IsActive)
            {
                outputColor = Vector3.Max(outputColor, Vector3.One * 0.01f);
            }
        }

        public override void OnWorldLoad()
        {
            ResetSky();
        }

        public override void OnWorldUnload()
        {
            ResetSky();
        }

        public override void Unload()
        {
            ResetSky();
            if (Main.dedServ)
            {
                return;
            }

            On_TileLightScanner.GetTileLight -= ApplyMinimumLight;
            if (SkyManager.Instance[SkyKey] is GoddessOfMemoryCelestialSky sky)
            {
                sky.Unload();
            }
        }
    }
}
