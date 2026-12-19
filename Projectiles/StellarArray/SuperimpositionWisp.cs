using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace StarsAbove.Projectiles.StellarArray
{
    public class SuperimpositionWisp : ModProjectile
    {
        public override string Texture => "StarsAbove/Projectiles/Empty";

        public override void SetDefaults()
        {
            Projectile.width = 18;
            Projectile.height = 18;
            Projectile.aiStyle = -1;
            Projectile.penetrate = -1;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.hide = true;
            Projectile.timeLeft = 2;
            Projectile.netImportant = true;
        }

        public override bool ShouldUpdatePosition()
        {
            return false;
        }

        public override bool CanHitPlayer(Player target)
        {
            return target.active && !target.dead && !target.ghost && target.whoAmI == Projectile.owner;
        }

        public override bool? CanHitNPC(NPC target)
        {
            return false;
        }

        public override void ModifyHitPlayer(Player target, ref Player.HurtModifiers modifiers)
        {
            modifiers.ModifyHurtInfo += (ref Player.HurtInfo info) =>
            {
                info.Damage = target.statLifeMax2 / 5;
            };
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            StarsAbovePlayer modPlayer = target.GetModPlayer<StarsAbovePlayer>();
            modPlayer.superimpositionPositions.Clear();
            modPlayer.superimpositionPositions.Enqueue(target.Center);
            for (int i = 0; i < 16; i++)
            {
                Vector2 direction = Vector2.UnitX.RotatedBy(i * MathHelper.TwoPi / 16f);
                Dust dust = Dust.NewDustPerfect(Projectile.Center + direction * 8f, DustID.LifeDrain, direction * 2f, 0, default, 1.2f);
                dust.noGravity = true;
                Dust ruby = Dust.NewDustPerfect(Projectile.Center + direction * 8f, DustID.GemRuby, direction * 2f, 0, Color.White, 1f);
                ruby.noGravity = true;
                ruby.noLight = false;
            }
            Projectile.Kill();
        }

        public override void AI()
        {
            if (Projectile.owner < 0 || Projectile.owner >= Main.maxPlayers)
            {
                Projectile.Kill();
                return;
            }
            Player player = Main.player[Projectile.owner];
            StarsAbovePlayer modPlayer = player.GetModPlayer<StarsAbovePlayer>();
            if (!player.active || player.dead || player.ghost || (Projectile.owner == Main.myPlayer && (modPlayer.superimposition != 2 || modPlayer.inCombat <= 0)))
            {
                Projectile.Kill();
                return;
            }

            Projectile.timeLeft = 2;
            Projectile.hostile = Projectile.owner == Main.myPlayer;
            if (Main.dedServ)
            {
                return;
            }
            if (modPlayer.superimpositionPositions.Count > 180)
            {
                Projectile.Center = modPlayer.superimpositionPositions.Peek();
            }
            Dust dust = Dust.NewDustPerfect(Projectile.Center, DustID.LifeDrain, Main.rand.NextVector2Circular(0.6f, 0.6f), 0, default, 1.5f);
            dust.noGravity = true;
            Dust ruby = Dust.NewDustPerfect(Projectile.Center, DustID.GemRuby, Main.rand.NextVector2Circular(0.6f, 0.6f), 0, Color.White, 1.3f);
            ruby.noGravity = true;
            ruby.noLight = false;
        }
    }
}
