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
    public class GoddessOfMemoryFallingStar : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.aiStyle = -1;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.alpha = 255;
            Projectile.timeLeft = 660;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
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
            if (time >= Projectile.ai[1])
            {
                if (!Main.dedServ && !Projectile.hostile)
                {
                    for (int i = 0; i < 20; i++)
                    {
                        Dust.NewDust(Projectile.Center, 0, 0, DustID.GemRuby, Main.rand.NextFloat(-9f, 9f), Main.rand.NextFloat(-9f, 9f), 150, default, 1.2f);
                    }
                }
                Projectile.hostile = true;
                Projectile.alpha = 0;
                Lighting.AddLight(Projectile.Center, 1f, 0f, 0f);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Color.White * Projectile.Opacity,
                MathHelper.Pi, new Vector2(27f, 34f), Projectile.scale, SpriteEffects.None, 0f);
            return false;
        }
    }
}
