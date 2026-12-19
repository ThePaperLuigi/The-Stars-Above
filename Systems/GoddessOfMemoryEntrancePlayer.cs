using Microsoft.Xna.Framework;
using StarsAbove.NPCs.GoddessOfMemory;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace StarsAbove.Systems
{
    //Simple flair to lerp camera to the boss's spawn position and spawn dust because I love dust
    public class GoddessOfMemoryEntrancePlayer : ModPlayer
    {
        private Vector2? phaseTwoCameraFocus;
        private int phaseTwoCameraReleaseTimeLeft;

        public override void OnEnterWorld()
        {
            ResetPhaseTwoCamera();
        }

        public override void UpdateDead()
        {
            ResetPhaseTwoCamera();
        }

        public override void ModifyScreenPosition()
        {
            if (Player.whoAmI != Main.myPlayer)
            {
                return;
            }

            UpdatePhaseTwoCamera();
            Vector2 screenCenter = new Vector2(Main.screenWidth, Main.screenHeight) * 0.5f;
            if (phaseTwoCameraFocus is Vector2 phaseTwoFocus)
            {
                float phaseTwoRelease = MathHelper.SmoothStep(0f, 1f, phaseTwoCameraReleaseTimeLeft / (float)GoddessOfMemoryArenaSystem.ReleaseDuration);
                Main.screenPosition = Vector2.Lerp(Main.screenPosition, phaseTwoFocus - screenCenter, phaseTwoRelease);
                return;
            }

            int elapsed = GoddessOfMemoryArenaSystem.EntranceTimer;
            if (elapsed < 0)
            {
                return;
            }

            float focus = MathHelper.SmoothStep(0f, 1f, elapsed / (float)GoddessOfMemoryArenaSystem.FocusDuration);
            int releaseElapsed = elapsed - GoddessOfMemoryArenaSystem.CameraReleaseTime;
            float release = MathHelper.SmoothStep(1f, 0f, releaseElapsed / (float)GoddessOfMemoryArenaSystem.ReleaseDuration);
            Vector2 cameraTarget = GoddessOfMemoryArenaSystem.FocusPosition - screenCenter;
            Main.screenPosition = Vector2.Lerp(Main.screenPosition, cameraTarget, focus * release);
        }

        public override void PostUpdate()
        {
            if (Main.dedServ || Player.whoAmI != Main.myPlayer)
            {
                return;
            }

            if (phaseTwoCameraReleaseTimeLeft > 0)
            {
                phaseTwoCameraReleaseTimeLeft--;
            }
            UpdatePhaseTwoCamera();
            int fireworkElapsed = GoddessOfMemoryArenaSystem.EntranceTimer - GoddessOfMemoryArenaSystem.FocusDuration;
            if (fireworkElapsed < 0 || fireworkElapsed >= GoddessOfMemoryArenaSystem.FireworkDuration)
            {
                return;
            }

            float progress = fireworkElapsed / (GoddessOfMemoryArenaSystem.FireworkDuration - 1f);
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

        private void UpdatePhaseTwoCamera()
        {
            if (!GoddessOfMemoryArenaSystem.IsActive || Player.dead || Player.ghost)
            {
                ResetPhaseTwoCamera();
                return;
            }

            int bossIndex = NPC.FindFirstNPC(ModContent.NPCType<GoddessOfMemoryBoss>());
            if (bossIndex >= 0 && bossIndex < Main.maxNPCs && Main.npc[bossIndex].ModNPC is GoddessOfMemoryBoss boss &&
                (boss.IsCastingPhase2Transition || boss.Phase2TransitionCutsceneTimeLeft > 0))
            {
                phaseTwoCameraFocus = boss.NPC.Center;
                phaseTwoCameraReleaseTimeLeft = GoddessOfMemoryArenaSystem.ReleaseDuration;
            }
            else if (phaseTwoCameraReleaseTimeLeft == 0)
            {
                phaseTwoCameraFocus = null;
            }
        }

        private void ResetPhaseTwoCamera()
        {
            phaseTwoCameraFocus = null;
            phaseTwoCameraReleaseTimeLeft = 0;
        }
    }
}
