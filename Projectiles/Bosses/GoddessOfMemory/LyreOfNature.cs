using Microsoft.Xna.Framework;
using StarsAbove.NPCs.GoddessOfMemory;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using static StarsAbove.NPCs.AttackLibrary.AttackLibrary;

namespace StarsAbove.Projectiles.Bosses.GoddessOfMemory
{
    public class LyreOfNature : ModProjectile
    {
        internal const float OrbitRadius = 120f;
        internal const int OrbitDuration = 8 * 60;
        private const int SummonCount = 3;
        private const int FadeDuration = 30;

        public override void SetDefaults()
        {
            Projectile.width = 80;
            Projectile.height = 80;
            Projectile.aiStyle = -1;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.alpha = 255;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 750;
        }

        public override bool ShouldUpdatePosition() => false;

        public override void AI()
        {
            int time = (int)++Projectile.ai[1];

            int bossIndex = NPC.FindFirstNPC(ModContent.NPCType<GoddessOfMemoryBoss>());
            if (bossIndex >= 0 && bossIndex < Main.maxNPCs && Main.npc[bossIndex].ai[0] != (float)ActionState.Dying)
            {
                NPC boss = Main.npc[bossIndex];
                float angle = MathHelper.TwoPi * (time - 1) / OrbitDuration;
                Projectile.Center = boss.Center - Vector2.UnitY.RotatedBy(angle) * OrbitRadius;
                if (Main.netMode != NetmodeID.MultiplayerClient && time == 1)
                {
                    int type = ModContent.ProjectileType<LyreOfNatureSummon>();
                    for (int i = 0; i < SummonCount; i++)
                    {
                        float startAngle = i * MathHelper.TwoPi / SummonCount;
                        Vector2 position = LyreOfNatureSummon.GetOrbitPosition(boss.Center, startAngle);
                        Projectile.NewProjectile(Projectile.GetSource_FromThis(), position, Vector2.Zero,
                            type, Projectile.damage, 0f, Projectile.owner, 0f, startAngle);
                    }
                }
            }
            else
            {
                if (Main.netMode == NetmodeID.MultiplayerClient && Projectile.alpha == 255)
                {
                    return;
                }

                Projectile.timeLeft = Math.Min(Projectile.timeLeft, FadeDuration);
            }

            int fadeTime = Math.Min(time, Projectile.timeLeft);
            Projectile.alpha = (int)MathHelper.Lerp(255f, 0f, MathHelper.Clamp(fadeTime / (float)FadeDuration, 0f, 1f));
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return Color.White * (1f - Projectile.alpha / 255f);
        }
    }
}
