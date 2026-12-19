using System;
using Microsoft.Xna.Framework;
using StarsAbove.Systems;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace StarsAbove.Projectiles.StellarNovas.LamentMournDespair
{
    public class LamentLightningEmitter : ModProjectile
    {
        private const float StrikeWidth = 440f;

        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.VortexLightning;

        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.aiStyle = -1;
            Projectile.hide = true;
            Projectile.timeLeft = 90;
            Projectile.netImportant = true;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            int targetIndex = (int)Projectile.ai[0];
            if (targetIndex >= 0 && targetIndex < Main.maxNPCs)
            {
                NPC target = Main.npc[targetIndex];
                if (target.active && target.type == (int)Projectile.ai[2])
                {
                    Projectile.Center = target.Center;
                }
                else
                {
                    Projectile.ai[0] = -1f;
                }
            }

            int time = (int)Projectile.ai[1]++;
            if (!Main.dedServ)
            {
                Lighting.AddLight(Projectile.Center, 0.65f, 0.18f, 0.9f);
                if (time % 9 == 0)
                {
                    SoundEngine.PlaySound(SoundID.DD2_LightningAuraZap, Projectile.Center);
                }
                if (time == 0)
                {
                    SoundEngine.PlaySound(StarsAboveAudio.SFX_WildHuntStorm, Projectile.Center);
                }
            }

            if (Main.myPlayer != Projectile.owner)
            {
                return;
            }

            StarsAbovePlayer modPlayer = Main.player[Projectile.owner].GetModPlayer<StarsAbovePlayer>();
            modPlayer.screenShakeTimerGlobal = Math.Max(modPlayer.screenShakeTimerGlobal, -99);
            if (time == 0)
            {
                ModContent.GetInstance<LamentCutsceneSystem>().StartBossLightningFlash(this);
            }
            if (time % 6 == 0)
            {
                int boltCount = Main.rand.Next(2, 6);
                float spacing = StrikeWidth / boltCount;
                var source = Projectile.GetSource_FromThis();
                for (int i = 0; i < boltCount; i++)
                {
                    float x = spacing * (i + Main.rand.NextFloat(0.2f, 0.8f)) - StrikeWidth * 0.5f;
                    Vector2 end = Projectile.Center + new Vector2(x, Main.rand.NextFloat(-60f, 165f));
                    Vector2 start = end + new Vector2(Main.rand.NextFloat(-65f, 65f), Main.rand.NextFloat(-475f, -365f));
                    int index = Projectile.NewProjectile(source, start, Vector2.Zero, ModContent.ProjectileType<LamentLightning>(),
                        Projectile.damage, 0f, Projectile.owner, end.X - start.X, end.Y - start.Y);
                    if (index >= 0 && index < Main.maxProjectiles)
                    {
                        Main.projectile[index].localAI[2] = Projectile.identity;
                    }
                }
            }
        }
    }
}
