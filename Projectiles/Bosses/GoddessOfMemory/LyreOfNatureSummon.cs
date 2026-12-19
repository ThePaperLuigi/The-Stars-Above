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
    public class LyreOfNatureSummon : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = 22;               //The width of projectile hitbox
            Projectile.height = 22;              //The height of projectile hitbox
            Projectile.aiStyle = -1;             //The ai style of the projectile, please reference the source code of Terraria
            Projectile.friendly = false;         //Can the projectile deal damage to enemies?
            Projectile.hostile = false;          //Can the projectile deal damage to the player?
            Projectile.timeLeft = 720;      //The live time for the projectile (60 = 1 second, so 600 is 10 seconds)
            Projectile.alpha = 255;             //The transparency of the projectile, 255 for completely transparent. (aiStyle 1 quickly fades the projectile in) Make sure to delete this if you aren't using an aiStyle that fades in. You'll wonder why your projectile is invisible.
            Projectile.ignoreWater = true;       //Does the projectile's speed be influenced by water?
            Projectile.tileCollide = false;      //Can the projectile collide with tiles?
        }

        public override bool ShouldUpdatePosition() => false;

        public override void AI()
        {
            int time = (int)++Projectile.ai[2];

            int bossIndex = NPC.FindFirstNPC(ModContent.NPCType<GoddessOfMemoryBoss>());
            if (bossIndex < 0 || bossIndex >= Main.maxNPCs || Main.npc[bossIndex].ai[0] == (float)ActionState.Dying)
            {
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    Projectile.Kill();
                }

                return;
            }

            NPC boss = Main.npc[bossIndex];
            float angle = Projectile.ai[1] + MathHelper.TwoPi * (time - 1) / LyreOfNature.OrbitDuration;
            Projectile.Center = GetOrbitPosition(boss.Center, angle);
            Projectile.alpha = (int)MathHelper.Lerp(255f, 0f, MathHelper.Clamp(time / 30f, 0f, 1f));
            if (!Main.dedServ)
            {
                if (time == 1)
                {
                    Vector2 origin = boss.Center - Vector2.UnitY * LyreOfNature.OrbitRadius;
                    Vector2 offset = Projectile.Center - origin;
                    Vector2 dustDirection = offset.SafeNormalize(Vector2.Zero);
                    int length = (int)offset.Length();
                    const int spacing = 24;
                    for (int distance = spacing; distance <= length; distance += spacing)
                    {
                        Dust dust = Dust.NewDustPerfect(origin + dustDirection * distance, DustID.GemRuby,
                            Vector2.Zero, 0, Color.White, 1.3f);
                        dust.noGravity = true;
                    }

                    SpawnRedDustRing();
                }

                if (time % 5 == 0)
                {
                    Vector2 position = Projectile.Center + Main.rand.NextVector2Circular(14f, 14f);
                    Dust dust = Dust.NewDustPerfect(position, DustID.GemRuby, Main.rand.NextVector2Circular(1f, 1f),
                        0, Color.White, 1f);
                    dust.noGravity = true;
                }
            }

            if (!boss.HasValidTarget)
            {
                return;
            }

            Vector2 direction = (Main.player[boss.target].Center - Projectile.Center).SafeNormalize(Vector2.UnitY);
            Projectile.rotation = direction.ToRotation();
            if (time % 120 != 0)
            {
                return;
            }

            if (!Main.dedServ)
            {
                SoundStyle sound = SoundID.DD2_EtherianPortalSpawnEnemy;
                SoundEngine.PlaySound(sound with { Volume = sound.Volume * 0.2f, MaxInstances = 0 }, Projectile.Center);
                SpawnRedDustRing();
            }

            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                int type = ModContent.ProjectileType<GoddessOfMemoryShot>();
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, direction * 1.6f,
                    type, Projectile.damage, 0f, Projectile.owner);
            }
        }

        internal static Vector2 GetOrbitPosition(Vector2 bossCenter, float angle)
        {
            return bossCenter - Vector2.UnitY.RotatedBy(angle) * 460f;
        }

        private void SpawnRedDustRing()
        {
            for (int i = 0; i < 16; i++)
            {
                Vector2 direction = (MathHelper.TwoPi * i / 16f).ToRotationVector2();
                Dust dust = Dust.NewDustPerfect(Projectile.Center + direction * 14f, DustID.FireworkFountain_Red, direction * 1.5f,
                    0, Color.White, 1.2f);
                dust.noGravity = true;
            }
        }

        public override void OnKill(int timeLeft)
        {
            if (!Main.dedServ)
            {
                SpawnRedDustRing();
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor),
                Projectile.rotation, texture.Size() * 0.5f, Projectile.scale, SpriteEffects.None, 0f);
            return false;
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return Color.White * (1f - Projectile.alpha / 255f);
        }
    }
}
