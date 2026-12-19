using Microsoft.Xna.Framework;
using StarsAbove.NPCs.GoddessOfMemory;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using static StarsAbove.NPCs.AttackLibrary.AttackLibrary;

namespace StarsAbove.Projectiles.Bosses.GoddessOfMemory
{
    public class GoddessOfMemoryPlantera : ModProjectile
    {
        internal const int SpriteHeight = 150;
        internal const float RiseDistance = 224f;
        private const int RiseDuration = 30;
        private const float FollowSpeed = 6f;
        private Vector2 MuzzlePosition => Projectile.Center - Vector2.UnitY * 55f;

        public override void SetDefaults()
        {
            Projectile.width = 105;
            Projectile.height = 105;
            Projectile.aiStyle = -1;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 480;
        }

        public override bool ShouldUpdatePosition() => false;

        public override void AI()
        {
            int bossIndex = NPC.FindFirstNPC(ModContent.NPCType<GoddessOfMemoryBoss>());
            NPC boss = bossIndex >= 0 && bossIndex < Main.maxNPCs && Main.npc[bossIndex].ai[0] != (float)ActionState.Dying ? Main.npc[bossIndex] : null;
            if (boss == null && Main.netMode != NetmodeID.MultiplayerClient)
            {
                Projectile.Kill();
                return;
            }

            int time = (int)++Projectile.ai[1];

            float progress = MathHelper.Clamp(time / (float)RiseDuration, 0f, 1f);
            float easedProgress = 1f - (1f - progress) * (1f - progress);
            float centerX = Projectile.Center.X;
            if (time >= RiseDuration && boss != null && boss.HasValidTarget)
            {
                float distance = Main.player[boss.target].Center.X - centerX;
                centerX += MathHelper.Clamp(distance, -FollowSpeed, FollowSpeed);
            }
            Projectile.Center = new Vector2(centerX, MathHelper.Lerp(Projectile.ai[2] + RiseDistance, Projectile.ai[2], easedProgress));
            AuthorityOfMemoriesEffects.EmitSpawnDust(Projectile, time - 1);
            Projectile.hostile = time >= RiseDuration;
            Projectile.rotation = -MathHelper.PiOver2;
            Lighting.AddLight(Projectile.Center, Vector3.One);

            if (time % 60 == 0)
            {
                SoundEngine.PlaySound(SoundID.Grass, MuzzlePosition);
                if (Main.netMode == NetmodeID.MultiplayerClient)
                {
                    return;
                }

                var source = Projectile.GetSource_FromThis();
                for (int i = -2; i <= 2; i++)
                {
                    Vector2 direction = (-Vector2.UnitY).RotatedBy(i * MathHelper.ToRadians(30f));
                    Projectile.NewProjectile(source, MuzzlePosition, direction * 6f,
                        ModContent.ProjectileType<GoddessOfMemoryPlanteraProjectile>(), Projectile.damage, 0f, Projectile.owner);
                }

                Projectile.netUpdate = true;
            }

            /*
            const int SporeInterval = 30;
            if (age % SporeInterval == 0)
            {
                int npcIndex = NPC.NewNPC(Projectile.GetSource_FromThis(), (int)Projectile.Center.X, (int)Projectile.Center.Y, NPCID.Spore);
                if (npcIndex < Main.maxNPCs && Main.netMode == NetmodeID.Server)
                {
                    NetMessage.SendData(MessageID.SyncNPC, number: npcIndex);
                }
            }
            */
        }

        public override void OnKill(int timeLeft)
        {
            AuthorityOfMemoriesEffects.EmitDustBurst(Projectile);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            AuthorityOfMemoriesEffects.DrawProjectile(Projectile);
            return false;
        }
    }
}
