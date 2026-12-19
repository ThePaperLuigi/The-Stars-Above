using StarsAbove.Systems;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace StarsAbove.Projectiles.Pets
{
    public class RiceShowerPet : ModProjectile
	{
		public override void SetStaticDefaults()
		{
			//
			//DrawOffsetX = -20;
			// DisplayName.SetDefault("Pyra"); // Automatic from .lang files
			Main.projFrames[Projectile.type] = 10;

			Main.projPet[Projectile.type] = true;
			ProjectileID.Sets.LightPet[Projectile.type] = true;
		}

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


			if (player.dead)
			{
				modPlayer.RiceShowerPet = false;
			}
			if (modPlayer.RiceShowerPet)
			{
				Projectile.timeLeft = 2;
			}
		}


	}

}