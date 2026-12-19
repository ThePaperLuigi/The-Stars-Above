using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StarsAbove.NPCs.GoddessOfMemory;
using StarsAbove.Utilities;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using static StarsAbove.NPCs.AttackLibrary.AttackLibrary;

namespace StarsAbove.Projectiles.Bosses.GoddessOfMemory
{
    public class SpearOfNavigationThrown : ModProjectile
    {
        private const int WindupDuration = 36;
        private const int TelegraphStartTime = WindupDuration - 18;
        private const int TelegraphLength = 2880;
        internal const float WindupHeight = 165f;
        private const float SpriteRotationOffset = MathHelper.Pi - MathHelper.PiOver4;
        private static readonly Vector2 SpriteOrigin = new Vector2(100f, 100f);

        private bool throwSoundPlayed;

        private float LaunchAngle => Projectile.ai[1];
        private bool Launched => Projectile.velocity != Vector2.Zero;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Projectile.type] = 20;
            ProjectileID.Sets.TrailingMode[Projectile.type] = 3;
            ProjectileID.Sets.DrawScreenCheckFluff[Projectile.type] = TelegraphLength + 50;
        }

        public override void SetDefaults()
        {
            Projectile.width = 24;
            Projectile.height = 24;
            Projectile.aiStyle = -1;
            Projectile.hostile = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 720;
        }

        public override void AI()
        {
            int time = (int)Projectile.ai[2]++;

            if (Launched)
            {
                UpdateFlight(time);
                return;
            }

            int bossIndex = NPC.FindFirstNPC(ModContent.NPCType<GoddessOfMemoryBoss>());
            if (bossIndex < 0 || bossIndex >= Main.maxNPCs || Main.npc[bossIndex].ai[0] == (float)ActionState.Dying)
            {
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    Projectile.Kill();
                }

                return;
            }

            float progress = MathHelper.Clamp(time / (float)WindupDuration, 0f, 1f);
            Projectile.rotation = LaunchAngle + SpriteRotationOffset - MathHelper.ToRadians(400f) * (1f - EaseHelper.OutQuad(progress));
            if (time < WindupDuration || Main.netMode == NetmodeID.MultiplayerClient)
            {
                return;
            }

            Projectile.velocity = LaunchAngle.ToRotationVector2() * 34f;
            UpdateFlight(time);
            Projectile.netUpdate = true;
        }

        private void UpdateFlight(int time)
        {
            int flightTime = time - WindupDuration;
            Projectile.rotation = Projectile.velocity.ToRotation() + SpriteRotationOffset;
            if (!Main.dedServ && !throwSoundPlayed && flightTime <= 6)
            {
                SoundEngine.PlaySound(SoundID.Item1 with { MaxInstances = 0 }, Projectile.Center);
                throwSoundPlayed = true;
            }
        }

        public override bool? CanDamage() => Launched;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            Vector2 direction = (Projectile.rotation - SpriteRotationOffset).ToRotationVector2();
            float collisionPoint = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(),
                Projectile.Center - direction * 55f, Projectile.Center + direction * 68f, Projectile.width, ref collisionPoint);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            int time = (int)Projectile.ai[2] - 1;
            if (Launched)
            {
                default(Effects.RedTrail).Draw(Projectile);
            }
            else if (time >= TelegraphStartTime && time < WindupDuration)
            {
                float charge = Utils.GetLerpValue(TelegraphStartTime, WindupDuration, time, clamped: true);
                Effects.ThreadOfFateBeam.DrawRedIndicator(Projectile.Center, Projectile.Center + LaunchAngle.ToRotationVector2() * TelegraphLength, charge);
            }

            Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, Projectile.GetAlpha(lightColor),
                Projectile.rotation, SpriteOrigin, Projectile.scale, SpriteEffects.None, 0f);
            return false;
        }

        public override Color? GetAlpha(Color lightColor) => Color.White;
    }
}
