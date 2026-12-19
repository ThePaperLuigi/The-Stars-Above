using StarsAbove.Systems;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace StarsAbove.Projectiles.Pets
{
    public class FloweryPet : ModProjectile
	{
		public override void SetStaticDefaults()
		{
			// DisplayName.SetDefault("Suspicious Looking Bunny-Girl"); // Automatic from .lang files
			Main.projFrames[Projectile.type] = 7;
			Main.projPet[Projectile.type] = true;
			ProjectileID.Sets.LightPet[Projectile.type] = true;
		}

		public override void SetDefaults()
		{
			Projectile.CloneDefaults(ProjectileID.ZephyrFish);
			AIType = ProjectileID.ZephyrFish;
			Projectile.light = 1f;
		}

		public override bool PreAI()
		{
			Player player = Main.player[Projectile.owner];
			player.zephyrfish = false; // Relic from AIType
			return true;
		}

		int frameTimer;
		public override void AI()
		{
			Player player = Main.player[Projectile.owner];
			WeaponPlayer modPlayer = player.GetModPlayer<WeaponPlayer>();
			Projectile.frame = frameTimer / 3;
			frameTimer++;
			if (frameTimer >= Main.projFrames[Projectile.type] * 3)
			{
				frameTimer = 0;
			}
			if (player.dead)
			{
				modPlayer.FloweryPet = false;
			}
			if (modPlayer.FloweryPet)
			{
				Projectile.timeLeft = 2;
			}
		}
	}

}