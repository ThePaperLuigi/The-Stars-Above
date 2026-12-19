using Microsoft.Xna.Framework;
using StarsAbove.NPCs.GoddessOfMemory;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using static StarsAbove.NPCs.AttackLibrary.AttackLibrary;

namespace StarsAbove.Projectiles.Bosses.GoddessOfMemory
{
    public class TomeOfStormsCircle : ModProjectile
    {
        internal const int ActivationDelay = 60;
        internal const float ExplosionRadius = 120f;
        private const int Descents = 6;
        private const int TendrilCount = 10;

        private int Time => (int)Projectile.ai[1];
        private int RowTime => Time % ActivationDelay;

        public override void SetDefaults()
        {
            Projectile.width = (int)(ExplosionRadius * 2f);
            Projectile.height = (int)(ExplosionRadius * 2f);
            Projectile.aiStyle = -1;
            Projectile.penetrate = -1;
            Projectile.friendly = false;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.hide = true;
            Projectile.timeLeft = (Descents + 1) * ActivationDelay + 1;
        }

        public override bool ShouldUpdatePosition()
        {
            return false;
        }

        public override bool? CanDamage()
        {
            return Time > 0 && RowTime == 0;
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            Vector2 closestPoint = targetHitbox.ClosestPointInRect(Projectile.Center);
            return Vector2.DistanceSquared(Projectile.Center, closestPoint) <= ExplosionRadius * ExplosionRadius;
        }

        public override void AI()
        {
            int bossIndex = NPC.FindFirstNPC(ModContent.NPCType<GoddessOfMemoryBoss>());
            if (bossIndex < 0 || bossIndex >= Main.maxNPCs || Main.npc[bossIndex].ai[0] == (float)ActionState.Dying)
            {
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    Projectile.Kill();
                }

                return;
            }

            Projectile.ai[1]++;
            if (Time > (Descents + 1) * ActivationDelay)
            {
                Projectile.Kill();
                return;
            }

            if (Time > 1 && RowTime == 1)
            {
                Projectile.position.Y += ExplosionRadius * 2f;
            }

            if (RowTime == 0)
            {
                Detonate();
            }
            else if (!Main.dedServ && (RowTime - 1) % 10 == 0)
            {
                for (int i = 0; i < 96; i++)
                {
                    Vector2 direction = (MathHelper.TwoPi * i / 96f).ToRotationVector2();
                    Dust dust = Dust.NewDustPerfect(Projectile.Center + direction * ExplosionRadius, DustID.GemRuby, Vector2.Zero, 0, Color.White, 0.7f);
                    dust.noGravity = true;
                    dust.noLight = false;
                }
            }
        }

        private void Detonate()
        {
            if (Main.dedServ)
            {
                return;
            }

            float rotation = Main.rand.NextFloat(MathHelper.TwoPi);
            float speed = ExplosionRadius * 1.25f / 90;
            for (int i = 0; i < TendrilCount; i++)
            {
                float angle = rotation + MathHelper.TwoPi * i / TendrilCount;
                var lightning = new TomeOfStormsLightning.LightningParticle(Projectile.Center, angle, speed);
                lightning.Update(ref Main.ParticleSystem_World_BehindPlayers.Settings);
                Main.ParticleSystem_World_BehindPlayers.Add(lightning);
            }

            SoundEngine.PlaySound(SoundID.DD2_LightningAuraZap, Projectile.Center);
            for (int i = 0; i < 48; i++)
            {
                Vector2 direction = (MathHelper.TwoPi * i / 48f).ToRotationVector2();
                Dust dust = Dust.NewDustPerfect(Projectile.Center + direction * ExplosionRadius, DustID.GemRuby, direction * 5f, 0, Color.White, 1.5f);
                dust.noGravity = true;
                dust.noLight = false;
            }

            for (int i = 0; i < 20; i++)
            {
                Dust.NewDust(Projectile.Center, 0, 0, DustID.GemRuby, Main.rand.NextFloat(-9f, 9f), Main.rand.NextFloat(-9f, 9f), 150, default, 1.2f);
                Dust.NewDust(Projectile.Center, 0, 0, DustID.FireworkFountain_Red, Main.rand.NextFloat(-9f, 9f), Main.rand.NextFloat(-9f, 9f), 150, default, 0.7f);
            }
        }
    }
}
