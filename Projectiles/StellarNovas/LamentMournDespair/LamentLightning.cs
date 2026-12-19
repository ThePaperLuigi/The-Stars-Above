using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Utilities;

namespace StarsAbove.Projectiles.StellarNovas.LamentMournDespair
{
    public class LamentLightning : ModProjectile
    {
        private const int BoltDuration = 9;
        private const int BoltSegments = 13;
        private Vector2[] points;

        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.VortexLightning;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.DrawScreenCheckFluff[Projectile.type] = 575;
        }

        public override void SetDefaults()
        {
            Projectile.width = 8;
            Projectile.height = 8;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = BoltDuration;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override bool? CanCutTiles()
        {
            return false;
        }

        public override bool? CanHitNPC(NPC target)
        {
            return target.CanBeChasedBy(Projectile) && !target.townNPC && !NPCID.Sets.CountsAsCritter[target.type];
        }

        public override bool CanHitPvp(Player target)
        {
            return false;
        }

        public override void AI()
        {
            if (points != null)
            {
                return;
            }

            Vector2 start = Projectile.Center;
            Vector2 end = start + new Vector2(Projectile.ai[0], Projectile.ai[1]);
            UnifiedRandom random = new UnifiedRandom(Projectile.identity);
            points = new Vector2[BoltSegments + 1];
            points[0] = start;
            points[BoltSegments] = end;
            for (int segment = 1; segment < BoltSegments; segment++)
            {
                points[segment] = Vector2.Lerp(start, end, segment / (float)BoltSegments);
                points[segment].X += random.NextFloat(-21.5f, 21.5f);
            }

            if (Main.dedServ)
            {
                return;
            }
            for (int segment = 1; segment <= 3; segment++)
            {
                Vector2 position = points[segment * BoltSegments / 4];
                Vector2 velocity = Main.rand.NextVector2Circular(3f, 3f);
                Dust gem = Dust.NewDustPerfect(position, DustID.GemAmethyst, velocity, 100, default, 1.1f);
                gem.noGravity = true;
            }

            SpawnEndpointEffects(start);
            SpawnEndpointEffects(end);
            if (Projectile.identity % 2 == 0)
            {
                Gore.NewGore(Projectile.GetSource_FromThis(), start - new Vector2(12f), Main.rand.NextVector2Circular(2.5f, 2.5f), Main.rand.Next(61, 64), 0.8f);
                Gore.NewGore(Projectile.GetSource_FromThis(), end - new Vector2(12f), Main.rand.NextVector2Circular(2.5f, 2.5f), Main.rand.Next(61, 64), 0.8f);
            }
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float collisionPoint = 0f;
            for (int i = 1; i < points.Length; i++)
            {
                if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), points[i - 1], points[i], Projectile.width, ref collisionPoint))
                {
                    return true;
                }
            }
            return false;
        }

        private static void SpawnEndpointEffects(Vector2 position)
        {
            for (int i = 0; i < 6; i++)
            {
                Vector2 velocity = Main.rand.NextVector2Circular(7f, 7f);
                Dust gem = Dust.NewDustPerfect(position, DustID.GemAmethyst, velocity, 80, default, Main.rand.NextFloat(1.2f, 1.8f));
                gem.noGravity = true;
            }

            for (int i = 0; i < 3; i++)
            {
                Vector2 velocity = Main.rand.NextVector2Circular(4f, 4f);
                Dust smoke = Dust.NewDustPerfect(position, DustID.Smoke, velocity, 100, default, Main.rand.NextFloat(1.4f, 2f));
                smoke.noGravity = true;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            DrawBolt(0f);
            return false;
        }

        internal void DrawBolt(float monochromeOpacity)
        {
            if (points == null)
            {
                return;
            }
            float opacity = Projectile.timeLeft / (float)BoltDuration;
            Texture2D lightning = TextureAssets.Extra[33].Value;
            Color outerColor = monochromeOpacity > 0f ? Color.Black * monochromeOpacity : new Color(171, 47, 255, 0);
            Color innerColor = monochromeOpacity > 0f ? Color.Black * monochromeOpacity : new Color(235, 186, 255, 0);
            DelegateMethods.f_1 = 1f;
            for (int i = 1; i < points.Length; i++)
            {
                Vector2 previous = points[i - 1] - Main.screenPosition;
                Vector2 next = points[i] - Main.screenPosition;
                DelegateMethods.c_1 = outerColor * (0.75f * opacity);
                Utils.DrawLaser(Main.spriteBatch, lightning, previous, next, new Vector2(0.525f), DelegateMethods.LightningLaserDraw);
                DelegateMethods.c_1 = innerColor * (0.8f * opacity);
                Utils.DrawLaser(Main.spriteBatch, lightning, previous, next, new Vector2(0.295f), DelegateMethods.LightningLaserDraw);
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Main.dedServ)
            {
                return;
            }
            for (int d = 0; d < 16; d++)
            {
                Dust.NewDust(target.Center, 0, 0, DustID.GemAmethyst, Main.rand.NextFloat(-5, 5), Main.rand.NextFloat(-5, 5), 150, default, 1.1f);
            }
            for (int d = 0; d < 8; d++)
            {
                Dust.NewDust(target.Center, 0, 0, DustID.FireworkFountain_Pink, Main.rand.NextFloat(-5, 5), Main.rand.NextFloat(-5, 5), 150, default, 0.3f);
                Dust.NewDust(target.Center, 0, 0, DustID.Smoke, Main.rand.NextFloat(-3, 3), Main.rand.NextFloat(-3, 3), 100, default, 1.3f);
            }
        }
    }
}
