using Microsoft.Xna.Framework;
using StarsAbove.NPCs.GoddessOfMemory;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using static StarsAbove.NPCs.AttackLibrary.AttackLibrary;

namespace StarsAbove.Projectiles.Bosses.GoddessOfMemory
{
    public class GoddessOfMemoryEyeBoss : ModProjectile
    {
        private const int WindupDuration = 30;
        private const int TelegraphLength = 4800;

        private float LaunchAngle => Projectile.velocity.ToRotation();

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.DrawScreenCheckFluff[Projectile.type] = TelegraphLength + 50;
        }

        public override void SetDefaults()
        {
            Projectile.width = 105;
            Projectile.height = 105;
            Projectile.aiStyle = -1;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 180;
        }

        public override bool ShouldUpdatePosition() => Projectile.hostile;

        public override void AI()
        {
            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                int bossIndex = NPC.FindFirstNPC(ModContent.NPCType<GoddessOfMemoryBoss>());
                if (bossIndex < 0 || bossIndex >= Main.maxNPCs || Main.npc[bossIndex].ai[0] == (float)ActionState.Dying)
                {
                    Projectile.Kill();
                    return;
                }
            }

            int time = (int)Projectile.ai[2]++;
            AuthorityOfMemoriesEffects.EmitSpawnDust(Projectile, time);
            if (!Main.dedServ && Projectile.ai[1] == 0f && Projectile.timeLeft == 180)
            {
                SoundEngine.PlaySound(SoundID.Roar with { Volume = SoundID.Roar.Volume * 0.5f, MaxInstances = 0 }, Projectile.Center);
            }

            Projectile.rotation = LaunchAngle;
            Lighting.AddLight(Projectile.Center, Vector3.One);
            if (time >= WindupDuration)
            {
                Projectile.hostile = true;
                Projectile.velocity = LaunchAngle.ToRotationVector2() * (12f + (time - WindupDuration) * 0.66f);
            }
        }

        public override void OnKill(int timeLeft)
        {
            AuthorityOfMemoriesEffects.EmitDustBurst(Projectile);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            int time = (int)Projectile.ai[2] - 1;
            if (time < WindupDuration)
            {
                float charge = Utils.GetLerpValue(0f, WindupDuration, time, clamped: true);
                Effects.ThreadOfFateBeam.DrawRedIndicator(Projectile.Center, Projectile.Center + LaunchAngle.ToRotationVector2() * TelegraphLength, charge);
            }

            AuthorityOfMemoriesEffects.DrawProjectile(Projectile);
            return false;
        }
    }
}
