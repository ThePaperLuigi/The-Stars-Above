using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace StarsAbove.Systems
{
    //Simple flair to lerp camera to the boss's spawn position and spawn dust because I love dust
    public class GoddessOfMemoryEntrancePlayer : ModPlayer
    {
        public override void ModifyScreenPosition()
        {
            int elapsed = GoddessOfMemoryArenaSystem.ElapsedTicks;
            if (elapsed < 0 || Player.whoAmI != Main.myPlayer)
            {
                return;
            }

            float focus = MathHelper.SmoothStep(0f, 1f, elapsed / (float)GoddessOfMemoryArenaSystem.FocusTicks);
            int releaseElapsed = elapsed - GoddessOfMemoryArenaSystem.FocusTicks - GoddessOfMemoryArenaSystem.FireworkTicks;
            float release = MathHelper.SmoothStep(1f, 0f, releaseElapsed / (float)GoddessOfMemoryArenaSystem.ReleaseTicks);
            Vector2 screenCenter = new Vector2(Main.screenWidth, Main.screenHeight) * 0.5f;
            Vector2 cameraTarget = GoddessOfMemoryArenaSystem.FocusPosition - screenCenter;
            Main.screenPosition = Vector2.Lerp(Main.screenPosition, cameraTarget, focus * release);
        }

        public override void PostUpdate()
        {
            if (Main.dedServ || Player.whoAmI != Main.myPlayer)
            {
                return;
            }

            int fireworkElapsed = GoddessOfMemoryArenaSystem.ElapsedTicks - GoddessOfMemoryArenaSystem.FocusTicks;
            if (fireworkElapsed < 0 || fireworkElapsed >= GoddessOfMemoryArenaSystem.FireworkTicks)
            {
                return;
            }

            float progress = fireworkElapsed / (GoddessOfMemoryArenaSystem.FireworkTicks - 1f);
            int count = 1 + (int)(progress * 8f);
            float radius = MathHelper.Lerp(240f, 130f, progress);
            for (int i = 0; i < count; i++)
            {
                Vector2 offset = Main.rand.NextVector2CircularEdge(radius, radius * 0.75f) * Main.rand.NextFloat(0.5f, 1f);
                int type = Main.rand.NextBool() ? DustID.Firework_Pink : DustID.Firework_Blue;
                Dust dust = Dust.NewDustPerfect(GoddessOfMemoryArenaSystem.FocusPosition + offset, type, -offset * 0.15f, Scale: Main.rand.NextFloat(0.85f, 1.2f));
                dust.noGravity = true;
            }
        }
    }
}
