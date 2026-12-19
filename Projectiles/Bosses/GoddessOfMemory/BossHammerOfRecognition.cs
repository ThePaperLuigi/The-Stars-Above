using Microsoft.Xna.Framework;
using StarsAbove.NPCs.GoddessOfMemory;
using StarsAbove.Utilities;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using static StarsAbove.NPCs.AttackLibrary.AttackLibrary;

namespace StarsAbove.Projectiles.Bosses.GoddessOfMemory
{
    public class BossHammerOfRecognition : ModProjectile
    {
        public const int TravelDuration = 60;

        private readonly bool[] hitPlayers = new bool[Main.maxPlayers];
        private Vector2 launchPosition;
        private Vector2 previousCenter;
        private int spinDirection = 1;

        private Vector2 TargetPosition => new Vector2(Projectile.ai[1], Projectile.ai[2]);

        public override void SetDefaults()
        {
            Projectile.width = 100;
            Projectile.height = 100;
            Projectile.aiStyle = -1;
            Projectile.penetrate = -1;
            Projectile.friendly = false;
            Projectile.hostile = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 2;
        }

        public override bool ShouldUpdatePosition()
        {
            return false;
        }

        private static NPC GetActiveBoss()
        {
            int bossIndex = NPC.FindFirstNPC(ModContent.NPCType<GoddessOfMemoryBoss>());
            return bossIndex >= 0 && bossIndex < Main.maxNPCs && Main.npc[bossIndex].ai[0] != (float)ActionState.Dying ? Main.npc[bossIndex] : null;
        }

        public override bool? CanDamage()
        {
            return Projectile.ai[0] > 0f && Projectile.ai[0] <= TravelDuration && GetActiveBoss() != null;
        }

        public override bool CanHitPlayer(Player target)
        {
            return target.active && !target.dead && !target.ghost && !hitPlayers[target.whoAmI];
        }

        public override bool? CanHitNPC(NPC target)
        {
            return false;
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            if (CanDamage() != true)
            {
                return false;
            }

            float collisionPoint = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), previousCenter, Projectile.Center,
                100f, ref collisionPoint);
        }

        public override void AI()
        {
            NPC boss = GetActiveBoss();
            if (boss == null)
            {
                Projectile.Kill();
                return;
            }

            Projectile.timeLeft = 2;
            float time = ++Projectile.ai[0];
            if (time > TravelDuration)
            {
                Projectile.Kill();
                return;
            }

            if (time == 1f)
            {
                launchPosition = Projectile.Center;
                if (!Main.dedServ)
                {
                    spinDirection = Main.rand.NextBool() ? 1 : -1;
                    SoundEngine.PlaySound(SoundID.Item1 with { MaxInstances = 0 }, launchPosition);
                }
            }

            previousCenter = Projectile.Center;
            float halfDuration = TravelDuration * 0.5f;
            if (time <= halfDuration)
            {
                float progress = time / halfDuration;
                Projectile.Center = Vector2.Lerp(launchPosition, TargetPosition, EaseHelper.OutQuad(progress));
            }
            else
            {
                float progress = (time - halfDuration) / halfDuration;
                Projectile.Center = Vector2.Lerp(TargetPosition, boss.Center, EaseHelper.InQuad(progress));
            }

            Projectile.velocity = Vector2.Zero;
            Projectile.rotation = (TargetPosition - launchPosition).ToRotation() - MathHelper.PiOver4 + MathHelper.Pi +
                spinDirection * time * MathHelper.PiOver4;
            Lighting.AddLight(Projectile.Center, Vector3.One);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            NPC boss = GetActiveBoss();
            if (info.Damage <= 0 || hitPlayers[target.whoAmI] || boss == null)
            {
                return;
            }

            hitPlayers[target.whoAmI] = true;
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                if (boss.life < boss.lifeMax && !boss.dontTakeDamage)
                {
                    SoundEngine.PlaySound(SoundID.Item29 with { MaxInstances = 0 }, boss.Center);
                }
                ModPacket packet = Mod.GetPacket();
                packet.Write((byte)1);
                packet.Write((short)boss.whoAmI);
                packet.Write(Projectile.identity);
                packet.Write(info.Damage);
                packet.Send();
                return;
            }

            ((GoddessOfMemoryBoss)boss.ModNPC).HealFromHammerOfRecognition(Projectile.identity, target.whoAmI, info.Damage);
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return Color.White;
        }
    }
}
