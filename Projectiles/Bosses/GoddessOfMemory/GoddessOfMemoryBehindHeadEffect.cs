using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StarsAbove.NPCs.GoddessOfMemory;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ModLoader;
using static StarsAbove.NPCs.AttackLibrary.AttackLibrary;

namespace StarsAbove.Projectiles.Bosses.GoddessOfMemory
{
    public class GoddessOfMemoryBehindHeadEffect : ModProjectile
    {
        private const float HeadOffsetX = 5f;
        private const float HeadOffsetY = -48f;
        private const float RotationSpeed = 0.01f;

        public override void SetDefaults()
        {
            Projectile.width = 128;
            Projectile.height = 128;
            Projectile.aiStyle = -1;
            Projectile.penetrate = -1;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.hide = true;
            Projectile.netImportant = true;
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

        public override void OnSpawn(IEntitySource source)
        {
            NPC boss = GetBoss();
            if (boss != null)
            {
                Projectile.Center = GetEffectCenter(boss);
            }
        }

        public override void AI()
        {
            NPC boss = GetBoss();
            if (boss == null)
            {
                Projectile.Kill();
                return;
            }

            Projectile.Center = GetEffectCenter(boss);
            float rotationSpeed = boss.ai[0] == (float)ActionState.Casting ? RotationSpeed * 2f : RotationSpeed;
            Projectile.rotation = MathHelper.WrapAngle(Projectile.rotation + rotationSpeed);
            Projectile.timeLeft = 2;
        }

        public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
        {
            behindNPCsAndTiles.Add(index);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            NPC boss = GetBoss();
            if (boss?.ModNPC is not GoddessOfMemoryBoss { IsPhaseTwo: true })
            {
                return false;
            }

            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Vector2 position = GetEffectCenter(boss) - Main.screenPosition;
            Main.EntitySpriteDraw(texture, position, null, Color.White * boss.Opacity, Projectile.rotation, texture.Size() * 0.5f, boss.scale, SpriteEffects.None, 0f);
            return false;
        }

        private NPC GetBoss()
        {
            int bossIndex = (int)Projectile.ai[0];
            if (bossIndex < 0 || bossIndex >= Main.maxNPCs)
            {
                return null;
            }

            NPC boss = Main.npc[bossIndex];
            return boss.active && boss.ModNPC is GoddessOfMemoryBoss ? boss : null;
        }

        private static Vector2 GetEffectCenter(NPC boss)
        {
            float offsetX = boss.direction == -1 ? HeadOffsetX : -HeadOffsetX;
            return boss.Center + new Vector2(offsetX, HeadOffsetY * boss.scale);
        }
    }
}
