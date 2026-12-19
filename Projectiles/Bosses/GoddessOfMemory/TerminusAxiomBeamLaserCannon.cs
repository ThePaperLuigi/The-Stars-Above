using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.ID;

namespace StarsAbove.Projectiles.Bosses.GoddessOfMemory
{
    public class TerminusAxiomBeamLaserCannon : TerminusAxiomLaserCannon
    {
        protected override int WindupDuration => 120;
        protected override bool Continuous => true;

        protected override float GetAngle(int time, float progress)
        {
            return -MathHelper.PiOver2 + MathHelper.TwoPi * Math.Max(0, time - WindupDuration) / (16 * 60);
        }

        public override void AI()
        {
            base.AI();
            int time = (int)Projectile.ai[2] - 1;
            if (!Main.dedServ && Projectile.active && time >= 0 && time < WindupDuration && time % 6 == 0)
            {
                EmitRubyRing();
            }
        }

        public override void OnKill(int timeLeft)
        {
            base.OnKill(timeLeft);
            if (!Main.dedServ)
            {
                EmitRubyRing();
            }
        }

        private void EmitRubyRing()
        {
            for (int i = 0; i < 60; i++)
            {
                Vector2 position = Projectile.Center + (MathHelper.TwoPi * i / 60f).ToRotationVector2() * 120f;
                Dust dust = Dust.NewDustPerfect(position, DustID.GemRuby, Vector2.Zero, 0, Color.White, 1.3f);
                dust.noGravity = true;
                dust.noLight = false;
            }
        }
    }
}
