using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StarsAbove.NPCs.GoddessOfMemory;
using StarsAbove.Systems;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using static StarsAbove.NPCs.AttackLibrary.AttackLibrary;

namespace StarsAbove.Projectiles.Bosses.GoddessOfMemory
{
    public class GoddessOfMemoryFleshWall : ModProjectile
    {
        internal const float SpawnOffset = 2152f;
        internal const int SpriteHeight = 1260;
        internal const int ToCenter = 2;
        private const int FadeOutDuration = 60;
        private const int MoveDuration = 480 - FadeOutDuration;

        private int Side => Projectile.ai[1] < 0f ? -1 : 1;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.DrawScreenCheckFluff[Projectile.type] = SpriteHeight / 2;
        }

        public override void SetDefaults()
        {
            Projectile.width = (int)(200 * 0.7f);
            Projectile.height = (int)(SpriteHeight * 0.7f);
            Projectile.aiStyle = -1;
            Projectile.hostile = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 480;
            Projectile.alpha = 255;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            int bossIndex = NPC.FindFirstNPC(ModContent.NPCType<GoddessOfMemoryBoss>());
            if (bossIndex < 0 || bossIndex >= Main.maxNPCs || Main.npc[bossIndex].ai[0] == (float)ActionState.Dying)
            {
                Projectile.Kill();
                return;
            }

            NPC boss = Main.npc[bossIndex];

            if (!Main.dedServ && Projectile.localAI[0] == 0f)
            {
                SoundEngine.PlaySound(SoundID.Roar with { Volume = SoundID.Roar.Volume * 0.5f, MaxInstances = 0 }, Projectile.Center);
                Projectile.localAI[0] = 1f;
            }

            int time = (int)++Projectile.ai[2];

            if (time > MoveDuration)
            {
                Projectile.velocity = Vector2.Zero;
            }
            else if (Projectile.ai[1] == Side * ToCenter)
            {
                float centerX = GoddessOfMemoryArenaSystem.IsActive ? GoddessOfMemoryArenaSystem.ActiveCenter.X : boss.Center.X;
                Projectile.velocity = Vector2.UnitX * ((centerX - Projectile.Center.X) / (MoveDuration - time + 1));
            }
            else
            {
                Projectile.velocity = Vector2.UnitX * (-Side * (SpawnOffset - 176f) / MoveDuration);
            }
            float opacity = MathHelper.Clamp(MathHelper.Min(time / 20f, (480 - time) / (float)FadeOutDuration), 0f, 1f);
            Projectile.alpha = (int)((1f - opacity) * 255f);
            Lighting.AddLight(Projectile.Center, Vector3.One * Projectile.Opacity);
        }

        public override bool? CanDamage()
        {
            return Projectile.alpha <= 127;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects effects = Side < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            AuthorityOfMemoriesEffects.DrawProjectile(Projectile, effects);
            return false;
        }
    }
}
