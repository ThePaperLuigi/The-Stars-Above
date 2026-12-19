using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StarsAbove.NPCs.GoddessOfMemory;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using static StarsAbove.NPCs.AttackLibrary.AttackLibrary;

namespace StarsAbove.Projectiles.Bosses.GoddessOfMemory
{
    public class ScytheOfCausalityButterfly : ModProjectile
    {
        protected const int FadeOutDuration = 30;

        protected virtual int Lifetime => 770;
        protected virtual Vector2 SpriteOrigin => new Vector2(18f, 17f);
        protected virtual Vector3 LightColor => new Vector3(0.6f, 0.18f, 0.22f);

        private static NPC GetActiveBoss()
        {
            int bossIndex = NPC.FindFirstNPC(ModContent.NPCType<GoddessOfMemoryBoss>());
            return bossIndex >= 0 && bossIndex < Main.maxNPCs && Main.npc[bossIndex].ai[0] != (float)ActionState.Dying ? Main.npc[bossIndex] : null;
        }

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 20;    //The length of old position to be recorded
            ProjectileID.Sets.TrailingMode[Projectile.type] = 3;
        }

        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.aiStyle = -1;
            Projectile.hostile = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = Lifetime;
            Projectile.alpha = 255;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            NPC boss = GetActiveBoss();
            if (boss == null)
            {
                Projectile.Kill();
                return;
            }

            float time = ++Projectile.ai[1];
            if (time >= Lifetime)
            {
                OnLifetimeExpired();
                Projectile.Kill();
                return;
            }

            float opacity = MathHelper.Clamp(MathHelper.Min(time / 20f, (Lifetime - time) / FadeOutDuration), 0f, 1f);
            Projectile.alpha = (int)((1f - opacity) * 255f);
            UpdateFlight(boss);
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            Lighting.AddLight(Projectile.Center, LightColor * (1f - Projectile.alpha / 255f));
        }

        protected virtual void UpdateFlight(NPC boss)
        {
        }

        protected virtual void OnLifetimeExpired()
        {
        }

        public override bool? CanDamage()
        {
            return Projectile.alpha <= 127;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            default(Effects.RedTrail).Draw(Projectile, 1f - Projectile.alpha / 255f);

            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor),
                Projectile.rotation, SpriteOrigin, Projectile.scale, SpriteEffects.None, 0f);
            return false;
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return Color.White * (1f - Projectile.alpha / 255f);
        }
    }
}
