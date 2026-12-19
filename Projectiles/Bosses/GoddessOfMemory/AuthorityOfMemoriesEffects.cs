using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;

namespace StarsAbove.Projectiles.Bosses.GoddessOfMemory
{
    internal static class AuthorityOfMemoriesEffects
    {
        //Shared betwen the Authority of Memory attacks (boss sprite attack, check miro. Need to add 2nd attack, plantera, duke)
        internal static void EmitSpawnDust(Projectile projectile, int time)
        {
            if (time > 6 || projectile.localAI[2] != 0f)
            {
                return;
            }

            projectile.localAI[2] = 1f;
            EmitDustBurst(projectile);
        }

        internal static void EmitDustBurst(Projectile projectile)
        {
            if (Main.dedServ)
            {
                return;
            }

            int shader = GameShaders.Armor.GetShaderIdFromItemId(ItemID.ShadowflameHadesDye);
            ArmorShaderData dye = GameShaders.Armor.GetSecondaryShader(shader, Main.LocalPlayer);
            for (int i = 0; i < 36; i++)
            {
                Vector2 direction = Main.rand.NextVector2CircularEdge(1f, 1f);
                Vector2 position = projectile.Center + direction * projectile.Size * 0.5f;
                Vector2 velocity = direction * Main.rand.NextFloat(3f, 12f);
                Dust dust = Dust.NewDustPerfect(position, DustID.Smoke, velocity, 0, default, Main.rand.NextFloat(1.5f, 2.5f));
                dust.noGravity = true;
                dust.shader = dye;
            }
        }

        internal static void DrawProjectile(Projectile projectile, SpriteEffects effects = SpriteEffects.None)
        {
            Texture2D texture = TextureAssets.Projectile[projectile.type].Value;
            Rectangle frame = texture.Frame(1, Main.projFrames[projectile.type], 0, projectile.frame);
            int shader = GameShaders.Armor.GetShaderIdFromItemId(ItemID.ShadowflameHadesDye);
            Main.instance.PrepareDrawnEntityDrawing(projectile, shader, null);
            Main.EntitySpriteDraw(texture, projectile.Center - Main.screenPosition, frame, Color.White * projectile.Opacity,
                projectile.rotation, frame.Size() * 0.5f, projectile.scale, effects, 0f);
            Main.instance.PrepareDrawnProjectileDrawing(projectile);
        }
    }
}
