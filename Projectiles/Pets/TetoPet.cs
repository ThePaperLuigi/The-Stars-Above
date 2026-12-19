using StarsAbove.Systems;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace StarsAbove.Projectiles.Pets
{
    public class TetoPet : ModProjectile
	{
		public override void SetStaticDefaults()
		{
			//
			//DrawOffsetX = -20;
			// DisplayName.SetDefault("Graha"); // Automatic from .lang files
			Main.projFrames[Projectile.type] = 13;

			Main.projPet[Projectile.type] = true;
			ProjectileID.Sets.LightPet[Projectile.type] = true;
		}
		int idleAnimation;
		public override void SetDefaults()
		{
			Projectile.CloneDefaults(ProjectileID.MiniMinotaur);
			AIType = ProjectileID.MiniMinotaur;
			//AnimationType = ProjectileID.BabyDino;
			Projectile.light = 1f;
			DrawOriginOffsetY = -8;
			DrawOffsetX = -20;
		}

		public override bool PreAI()
		{
			Player player = Main.player[Projectile.owner];
			player.miniMinotaur = false; // Relic from AIType
			return true;
		}

		public override void AI()
		{
			Projectile.velocity.X *= 1.00f;
			Player player = Main.player[Projectile.owner];
			WeaponPlayer modPlayer = player.GetModPlayer<WeaponPlayer>();



			if(Projectile.velocity.X == 0)
            {
				idleAnimation++;
				if(idleAnimation >= 14400 && idleAnimation < 14410)
                {
					Projectile.frame = 10;
                }
				if (idleAnimation >= 14410 && idleAnimation < 14420)
				{
					Projectile.frame = 11;
				}
				if (idleAnimation >= 14420 && idleAnimation < 14620)
				{
					Projectile.frame = 12;
				}
				if (idleAnimation >= 14620 && idleAnimation < 14630)
				{
					Projectile.frame = 11;
				}
				if (idleAnimation >= 14630 && idleAnimation < 14640)
				{
					Projectile.frame = 10;
				}

				if (idleAnimation >= 14640)
                {
					idleAnimation = 0;
                }
			}
			else
            {
				idleAnimation = 0;
            }

			if (player.dead)
			{
				modPlayer.TetoPet = false;
			}
			if (modPlayer.TetoPet)
			{
				Projectile.timeLeft = 2;
			}
		}


	}

}