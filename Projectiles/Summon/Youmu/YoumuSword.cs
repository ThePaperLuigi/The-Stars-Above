using Microsoft.Xna.Framework;
using StarsAbove.Projectiles.Generics;
using Terraria;
using Terraria.GameContent.Drawing;
using Terraria.ModLoader;

namespace StarsAbove.Projectiles.Summon.Youmu
{
    public class YoumuSword : StarsAboveSword
    {
        public override bool UseRecoil => false;
        public override bool DoSpin => false;
        public override float BaseDistance => 52;
        public override Color BackDarkColor => new Color(72, 70, 96);
        public override Color MiddleMediumColor => new Color(157, 169, 190);
        public override Color FrontLightColor => new Color(216, 224, 235);
        public override bool CenterOnPlayer => true;
        public override bool Rotate45Degrees => false;
        public override float EffectScaleAdder => 1f;
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 1;
        }
        public override void SetDefaults()
        {
            Projectile.DamageType = DamageClass.Summon;
            Projectile.width = 44;
            Projectile.height = 44;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }
        public override bool PreAI()
        {
            Player player = Main.player[Projectile.owner];
            //DrawOriginOffsetY = -6;
            return true;
        }
        public override void PostAI()
        {
            bool flipped = PlayerDirection == 1 ? SwingDirection == 1 : SwingDirection == 0;
            Projectile.rotation += flipped ? MathHelper.PiOver2 : -MathHelper.PiOver2;
        }
        public override void ModifyDamageHitbox(ref Rectangle hitbox)
        {
            hitbox.X -= 30;
            hitbox.Y -= 30;
            hitbox.Width += 60;
            hitbox.Height += 60;
            base.ModifyDamageHitbox(ref hitbox);
        }
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            // Vanilla has several particles that can easily be used anywhere.
            // The particles from the Particle Orchestra are predefined by vanilla and most can not be customized that much.
            // Use auto complete to see the other ParticleOrchestraType types there are.
            // Here we are spawning the Excalibur particle randomly inside of the target's hitbox.
            ParticleOrchestrator.RequestParticleSpawn(clientOnly: false, ParticleOrchestraType.Excalibur,
                new ParticleOrchestraSettings { PositionInWorld = Main.rand.NextVector2FromRectangle(target.Hitbox) },
                Projectile.owner);

            // You could also spawn dusts at the enemy position. Here is simple an example:
            // Dust.NewDust(Main.rand.NextVector2FromRectangle(target.Hitbox), 0, 0, ModContent.DustType<Content.Dusts.Sparkle>());

            // Set the target's hit direction to away from the player so the knockback is in the correct direction.
            hit.HitDirection = Main.player[Projectile.owner].Center.X < target.Center.X ? 1 : -1;
        }
        public override void OnKill(int timeLeft)
        {


        }
    }
}
