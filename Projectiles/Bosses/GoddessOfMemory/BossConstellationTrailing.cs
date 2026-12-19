using Microsoft.Xna.Framework;
using StarsAbove.NPCs.GoddessOfMemory;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using static StarsAbove.NPCs.AttackLibrary.AttackLibrary;

namespace StarsAbove.Projectiles.Bosses.GoddessOfMemory
{
    public class BossConstellationTrailing : ModProjectile
    {
        private Vector2[] path;
        private int castTimer;
        private int starIndex;

        public override void SetDefaults()
        {
            Projectile.width = 1;
            Projectile.height = 1;
            Projectile.aiStyle = -1;
            Projectile.penetrate = -1;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.hide = true;
            Projectile.timeLeft = 2;
        }

        public override bool ShouldUpdatePosition()
        {
            return false;
        }

        public override bool? CanDamage()
        {
            return false;
        }

        public override void AI()
        {
            Projectile.timeLeft = 2;
            if (Projectile.localAI[0] != Projectile.ai[1])
            {
                if (Projectile.localAI[0] > 0f)
                {
                    SoundEngine.PlaySound(SoundID.DD2_PhantomPhoenixShot with { Variants = new[] { 0 } }, Projectile.Center);
                }
                Projectile.localAI[0] = Projectile.ai[1];
                SoundEngine.PlaySound(SoundID.DD2_EtherianPortalSpawnEnemy, Projectile.Center);
            }

            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                return;
            }

            int targetIndex = (int)Projectile.ai[0];
            int bossIndex = NPC.FindFirstNPC(ModContent.NPCType<GoddessOfMemoryBoss>());
            if (targetIndex < 0 || targetIndex >= Main.maxPlayers || bossIndex < 0 || bossIndex >= Main.maxNPCs || Projectile.ai[1] <= 0f)
            {
                Projectile.Kill();
                return;
            }

            Player target = Main.player[targetIndex];
            NPC boss = Main.npc[bossIndex];
            if (!target.active || target.dead || boss.ai[0] == (float)ActionState.Dying)
            {
                Projectile.Kill();
                return;
            }

            if (path == null)
            {
                path = CreateConstellationPath(Projectile.Center, target.Center, Main.rand.Next(5, 8), true);
                path[0] = Projectile.Center;
            }

            int duration = (path.Length - 1) * BossConstellationAttackStar.SpawnInterval + BossConstellationAttackStar.ActivationDelay;
            if (starIndex >= 0 && starIndex < path.Length && castTimer >= starIndex * BossConstellationAttackStar.SpawnInterval)
            {
                bool isLastStar = starIndex == path.Length - 1;
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), path[starIndex], starIndex > 0 ? path[starIndex - 1] - path[starIndex] : Vector2.Zero,
                    ModContent.ProjectileType<BossConstellationAttackStar>(), Projectile.damage, 0f, Main.myPlayer, 0f, duration - castTimer, isLastStar ? 1f : 0f);
                starIndex++;
            }

            if (castTimer < duration)
            {
                castTimer++;
                return;
            }

            Projectile.Center = path[path.Length - 1];
            Projectile.ai[1]--;
            if (Projectile.ai[1] <= 0f)
            {
                Projectile.Kill();
                return;
            }

            path = null;
            castTimer = 0;
            starIndex = 0;
            Projectile.netUpdate = true;
        }

        public override void OnKill(int timeLeft)
        {
            if (Projectile.localAI[0] == 1f)
            {
                SoundEngine.PlaySound(SoundID.DD2_PhantomPhoenixShot with { Variants = new[] { 0 } }, Projectile.Center);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            return false;
        }
    }
}
