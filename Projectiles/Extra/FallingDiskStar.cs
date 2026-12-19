using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StarsAbove.Items.Consumables;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.ModLoader;

namespace StarsAbove.Projectiles.Extra
{
    public class FallingDiskStar : ModProjectile
    {
        internal const int FallDuration = 45;
        private bool hitGround;

        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.aiStyle = -1;
            Projectile.penetrate = -1;
            Projectile.timeLeft = FallDuration;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            if (Projectile.owner < 0 || Projectile.owner >= Main.maxPlayers || !Main.player[Projectile.owner].active || Main.player[Projectile.owner].dead)
            {
                Projectile.Kill();
                return;
            }

            if (Projectile.velocity.X != 0f)
            {
                Projectile.rotation = Projectile.velocity.ToRotation();
            }
            Projectile.localAI[0]++;
            if (Projectile.localAI[0] > 30)
            {
                Projectile.tileCollide = true;
                if (Projectile.Bottom.Y + Projectile.velocity.Y >= Main.bottomWorld - 672f)
                {
                    Projectile.Kill();
                    return;
                }
            }
            if (!Main.dedServ && Projectile.velocity != Vector2.Zero)
            {
                Lighting.AddLight(Projectile.Center, 0.1f, 0.45f, 0.9f);
                Dust dust = Dust.NewDustPerfect(Projectile.Center, DustID.GemSapphire,
                    -Projectile.velocity * 0.25f + Main.rand.NextVector2Circular(1f, 1f), 50, default, 1.1f);
                dust.noGravity = true;
                if ((int)Projectile.localAI[0] % 4 == 0)
                {
                    Dust star = Dust.NewDustPerfect(Projectile.Center, ModContent.DustType<Dusts.Star>(),
                        -Projectile.velocity * 0.5f + Main.rand.NextVector2Circular(1.5f, 1.5f), 0, Color.DeepSkyBlue, 0.6f);
                    star.position -= (star.frame.Size() * 0.5f - new Vector2(4f)) * star.scale;
                }
            }
        }

        public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
        {
            fallThrough = false; // Don't fall through platforms
            return true; // Collide with tiles
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            hitGround = true;
            return true;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Color.White,
                Projectile.rotation, new Vector2(68f, 17f), Projectile.scale, SpriteEffects.None, 0f);
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            if (Main.dedServ || Projectile.owner < 0 || Projectile.owner >= Main.maxPlayers)
            {
                return;
            }

            Player player = Main.player[Projectile.owner];
            if (!player.active || player.dead)
            {
                return;
            }

            if (Projectile.owner == Main.myPlayer)
            {
                var modPlayer = player.GetModPlayer<StarsAbovePlayer>();
                if (!modPlayer.hasReceivedSpatialDisk)
                {
                    player.QuickSpawnItem(player.GetSource_GiftOrReward(), ModContent.ItemType<SpatialDisk>());
                    modPlayer.hasReceivedSpatialDisk = true;
                }
                modPlayer.screenShakeVelocity = modPlayer.screenShakeTimerGlobal <= -100f ? 300 : System.Math.Max(300, modPlayer.screenShakeVelocity);
                modPlayer.screenShakeTimerGlobal = System.Math.Max(modPlayer.screenShakeTimerGlobal, -94f);
            }

            SoundEngine.PlaySound(SoundID.Item10, Projectile.Center);
            if (hitGround)
            {
                SoundEngine.PlaySound(SoundID.Item29, Projectile.Center);
            }

            ParticleOrchestrator.RequestParticleSpawn(clientOnly: true, ParticleOrchestraType.TrueExcalibur,
                new ParticleOrchestraSettings { PositionInWorld = Projectile.Center },
                Projectile.owner);
            for (int i = 0; i < 36; i++)
            {
                Vector2 velocity = Vector2.UnitX.RotatedByRandom(MathHelper.Pi) * Main.rand.NextFloat(2f, 9f);
                Dust star = Dust.NewDustPerfect(Projectile.Center, ModContent.DustType<Dusts.Star>(), velocity, 0, Color.DeepSkyBlue, Main.rand.NextFloat(0.65f, 1.1f));
                star.position -= (star.frame.Size() * 0.5f - new Vector2(4f)) * star.scale;
            }
            for (int i = 0; i < 48; i++)
            {
                Vector2 direction = Vector2.UnitX.RotatedBy(i * MathHelper.TwoPi / 48f);
                Dust circle = Dust.NewDustPerfect(Projectile.Center + direction * 12f, DustID.GemSapphire, direction * 6f, 30, default, 1.4f);
                circle.noGravity = true;
            }
            for (int i = 0; i < 40; i++)
            {
                Vector2 velocity = -Vector2.UnitY.RotatedByRandom(0.22f) * Main.rand.NextFloat(5f, 12f);
                Dust.NewDustPerfect(Projectile.Center, DustID.GemSapphire, velocity, 0, default, Main.rand.NextFloat(1.1f, 1.6f));
            }
        }
    }
}
