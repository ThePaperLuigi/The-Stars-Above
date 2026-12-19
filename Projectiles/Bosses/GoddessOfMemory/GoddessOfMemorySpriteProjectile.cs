using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StarsAbove.NPCs.GoddessOfMemory;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using static StarsAbove.NPCs.AttackLibrary.AttackLibrary;

namespace StarsAbove.Projectiles.Bosses.GoddessOfMemory
{
    public abstract class GoddessOfMemorySpriteProjectile : ModProjectile
    {
        protected abstract int FrameCount { get; }
        protected virtual float AnimationSpeed => 1f;
        protected virtual int AnimationDuration => (int)Math.Ceiling(FrameCount * GoddessOfMemoryBoss.IdleFrameDuration / AnimationSpeed);

        protected static NPC GetActiveBoss()
        {
            int bossIndex = NPC.FindFirstNPC(ModContent.NPCType<GoddessOfMemoryBoss>());
            return bossIndex >= 0 && bossIndex < Main.maxNPCs && Main.npc[bossIndex].ai[0] != (float)ActionState.Dying ? Main.npc[bossIndex] : null;
        }

        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = FrameCount;
        }

        public override void SetDefaults()
        {
            Projectile.width = 200;
            Projectile.height = 200;
            Projectile.aiStyle = -1;
            Projectile.penetrate = -1;
            Projectile.scale = 1f;
            Projectile.alpha = 0;
            Projectile.damage = 0;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 2;
        }

        public override bool? CanDamage()
        {
            return false;
        }

        public override bool ShouldUpdatePosition()
        {
            return false;
        }

        public override void AI()
        {
            NPC boss = GetActiveBoss();
            if (boss == null || ShouldEndAnimation(boss))
            {
                Projectile.Kill();
                return;
            }

            Projectile.Center = boss.Center;
            Projectile.velocity = Vector2.Zero;
            Projectile.direction = boss.direction;
            Projectile.spriteDirection = -boss.direction;

            float elapsed = Projectile.ai[1];
            Projectile.frame = (int)(elapsed * AnimationSpeed / GoddessOfMemoryBoss.IdleFrameDuration) % FrameCount;
            UpdateOpacity(elapsed);
            Projectile.ai[1]++;
            Projectile.timeLeft = 2;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            NPC boss = GetActiveBoss();
            if (boss == null)
            {
                return false;
            }

            Texture2D texture = GetSpriteTexture(boss);
            Rectangle frame = texture.Frame(1, FrameCount, 0, Projectile.frame);
            Vector2 drawPosition = boss.Center - Main.screenPosition;
            SpriteEffects effects = boss.direction == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            Main.EntitySpriteDraw(texture, drawPosition, frame, Projectile.GetAlpha(lightColor), boss.rotation, frame.Size() * 0.5f, boss.scale, effects, 0f);
            return false;
        }

        protected virtual Texture2D GetSpriteTexture(NPC boss)
        {
            return TextureAssets.Projectile[Projectile.type].Value;
        }

        protected virtual bool ShouldEndAnimation(NPC boss)
        {
            return Projectile.ai[1] >= AnimationDuration;
        }

        protected virtual void UpdateOpacity(float elapsed)
        {
            Projectile.alpha = 0;
        }
    }
}
