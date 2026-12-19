using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StarsAbove.NPCs.GoddessOfMemory;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using static StarsAbove.NPCs.AttackLibrary.AttackLibrary;

namespace StarsAbove.Projectiles.Bosses.GoddessOfMemory
{
    public class ScytheOfCausality : ModProjectile
    {
        public const float FallHeight = 480f;
        private const int FallDuration = 54;
        private const int SlowDuration = 12;
        private const int BurstDelay = 12;
        private static readonly Vector2 SpriteOrigin = new Vector2(101f, 98f);

        private static NPC GetActiveBoss()
        {
            int bossIndex = NPC.FindFirstNPC(ModContent.NPCType<GoddessOfMemoryBoss>());
            return bossIndex >= 0 && bossIndex < Main.maxNPCs && Main.npc[bossIndex].ai[0] != (float)ActionState.Dying ? Main.npc[bossIndex] : null;
        }

        public override void SetDefaults()
        {
            Projectile.width = 72;
            Projectile.height = 72;
            Projectile.aiStyle = -1;
            Projectile.penetrate = -1;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 67;
        }

        public override bool? CanDamage()
        {
            return GetActiveBoss() != null;
        }

        public override void AI()
        {
            NPC boss = GetActiveBoss();
            if (boss == null)
            {
                Projectile.Kill();
                return;
            }

            float time = Projectile.ai[2]++;
            if (time >= FallDuration + BurstDelay)
            {
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    OnLifetimeExpired(boss);
                }

                Projectile.Kill();
                return;
            }

            float speedRatio = MathHelper.Clamp((FallDuration - time - 0.5f) / SlowDuration, 0f, 1f);
            Projectile.velocity = Vector2.UnitY * (FallHeight / (FallDuration - SlowDuration * 0.5f)) * speedRatio;
            Projectile.rotation -= MathHelper.Lerp(0.06f, 0.32f, speedRatio);
        }

        protected virtual void OnLifetimeExpired(NPC boss)
        {
            var source = Projectile.GetSource_FromThis();
            for (int i = 0; i < 8; i++)
            {
                Vector2 velocity = (i * MathHelper.PiOver4).ToRotationVector2() * 4f;
                Projectile.NewProjectile(source, Projectile.Center, velocity, ModContent.ProjectileType<ScytheOfCausalityButterfly>(),
                    Projectile.damage, 0f, Main.myPlayer);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor),
                Projectile.rotation, SpriteOrigin, Projectile.scale, SpriteEffects.None, 0f);
            return false;
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return Color.White;
        }

        public override void OnKill(int timeLeft)
        {
            if (Projectile.ai[2] >= FallDuration && GetActiveBoss() != null)
            {
                PlayBurst(Projectile.Center);
            }
        }

        internal static void PlayBurst(Vector2 center)
        {
            if (Main.dedServ)
            {
                return;
            }

            SoundStyle sound = SoundID.DD2_PhantomPhoenixShot;
            SoundEngine.PlaySound(sound with { Variants = new[] { 2 }, Volume = sound.Volume * 0.5f, MaxInstances = 0 }, center);
            for (int i = 0; i < 60; i++)
            {
                Vector2 velocity = Main.rand.NextVector2CircularEdge(1f, 1f) * Main.rand.NextFloat(3f, 12f);
                Dust dust = Dust.NewDustPerfect(center, DustID.FireworkFountain_Red, velocity, 0, Color.White, 1.5f);
                dust.noGravity = true;
            }
        }
    }
}
