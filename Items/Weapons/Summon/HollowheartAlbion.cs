using Microsoft.Xna.Framework;
using StarsAbove.Items.Essences;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using static Terraria.ModLoader.ModContent;
using Terraria.Audio;
using Terraria.GameContent.Creative;
using StarsAbove.Systems;
using StarsAbove.Systems;

namespace StarsAbove.Items.Weapons.Summon
{
    public class HollowheartAlbion : ModItem
	{
		public override void SetStaticDefaults()
		{
			/* Tooltip.SetDefault("Holding this weapon summons [c/D66AAB:Melusine] and [c/6AD6AF:Arondight] to circle you, aiming at your cursor" +
				"\nLeft click to fire from [c/D66AAB:Melusine]" +
				"\nAttacking with [c/D66AAB:Melusine] fires a missile that has a 50% chance to apply Burning to foes struck for 6 seconds" +
				"\nStriking Frostburned foes with [c/D66AAB:Melusine] will deal extra critical damage and expel Frostburn" +
				"\nRight click to fire from [c/6AD6AF:Arondight]" +
				"\nAttacking with [c/6AD6AF:Arondight] fires a missile that has a 50% chance to apply Frostburn to foes struck for 6 seconds" +
				"\nStriking Burning foes with [c/6AD6AF:Arondight] will deal extra critical damage and quench Burn" +
				"\nBullets will travel through walls" +
				"\nThis weapon can not crit unless criteria is met" +
				"\n'Even if it's just for a short dream, my wings will fly for your sake.'" +
				$""); */  //The (English) text shown below your weapon's name
			CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 1;
			ItemID.Sets.ItemsThatAllowRepeatedRightClick[Item.type] = true;

		}

		public override void SetDefaults()
		{
			Item.damage = 26;           //The damage of your weapon
			Item.DamageType = DamageClass.Summon;
			Item.width = 220;            //Weapon's texture's width
			Item.height = 68;           //Weapon's texture's height
			Item.useTime = 35;          //The time span of using the weapon. Remember in terraria, 60 frames is a second.
			Item.useAnimation = 35;         //The time span of the using animation of the weapon, suggest set it the same as useTime.
			Item.useStyle = 5;          //The use style of weapon, 1 for swinging, 2 for drinking, 3 act like shortsword, 4 for use like life crystal, 5 for use staffs or guns
			Item.knockBack = 12;         //The force of knockback of the weapon. Maximum is 20
			Item.value = Item.buyPrice(gold: 1);           //The value of the weapon
			Item.rare = ItemRarityID.Pink;              //The rarity of the weapon, from -1 to 13
			Item.UseSound = StarsAboveAudio.SFX_AlbionBlast;
			Item.autoReuse = true;          //Whether the weapon can use automatically by pressing mousebutton
			Item.noMelee = true; // Important because the spear is actually a projectile instead of an item. This prevents the melee hitbox of this item.
			Item.noUseGraphic = true; // Important, it's kind of wired if people see two spears at one time. This prevents the melee animation of this item.
			Item.shoot = ProjectileType<Projectiles.Summon.HollowheartAlbion.MelusineBeam>();
			Item.shootSpeed = 90f;
			Item.value = Item.buyPrice(gold: 1);           //The value of the weapon
		}
		 
		public override bool AltFunctionUse(Player player)
		{
			return true;
		}

		public override bool CanUseItem(Player player)
		{
			


			


			return base.CanUseItem(player);

		}

		public override void MeleeEffects(Player player, Rectangle hitbox)
		{
			if (Main.rand.NextBool(3))
			{
				//Emit dusts when swing the sword

				Dust.NewDust(new Vector2(hitbox.X, hitbox.Y), hitbox.Width, hitbox.Height, 269);



			}
		}
		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
		{
			if (player.altFunctionUse == 2)
			{

				type = ProjectileType<Projectiles.Summon.HollowheartAlbion.ArondightBeam>();
				position = player.GetModPlayer<WeaponPlayer>().arondightPosition;

				float launchSpeed = 36f;  //projectile speed
				Vector2 mousePosition = Main.MouseWorld;
				Vector2 direction = (mousePosition - position).SafeNormalize(Vector2.UnitX * player.direction);
				velocity = direction * launchSpeed;
				Projectile.NewProjectile(source, position.X, position.Y, velocity.X, velocity.Y, type, damage, 0f, player.whoAmI);

				return false;
			}
			else
			{
				type = ProjectileType<Projectiles.Summon.HollowheartAlbion.MelusineBeam>();

				position = player.GetModPlayer<WeaponPlayer>().melusinePosition;//Synced from the projectile

				float launchSpeed = 36f;
				Vector2 mousePosition = Main.MouseWorld;
				Vector2 direction = (mousePosition - position).SafeNormalize(Vector2.UnitX * player.direction);
				velocity = direction * launchSpeed;

				Projectile.NewProjectile(source, position.X, position.Y, velocity.X, velocity.Y, type, damage, 0f, player.whoAmI);

				return false;
			}
		}

		public override void HoldItem(Player player)
		{
			
			player.GetModPlayer<WeaponPlayer>().albionHeld = 10;
			if (player.ownedProjectileCounts[ProjectileType<Projectiles.Summon.HollowheartAlbion.Melusine>()] < 1)
			{
				player.GetModPlayer<WeaponPlayer>().melusinePosition = player.Center + Vector2.UnitX * 168f;
				if (player.whoAmI == Main.myPlayer)
				{
					Projectile.NewProjectile(player.GetSource_ItemUse(player.HeldItem), player.GetModPlayer<WeaponPlayer>().melusinePosition, Vector2.Zero, ProjectileType<Projectiles.Summon.HollowheartAlbion.Melusine>(), 0, 4, player.whoAmI, 0f);
				}


			}
			if (player.ownedProjectileCounts[ProjectileType<Projectiles.Summon.HollowheartAlbion.Arondight>()] < 1)
			{
				player.GetModPlayer<WeaponPlayer>().arondightPosition = player.Center - Vector2.UnitX * 168f;
				if (player.whoAmI == Main.myPlayer)
				{
					Projectile.NewProjectile(player.GetSource_ItemUse(player.HeldItem), player.GetModPlayer<WeaponPlayer>().arondightPosition, Vector2.Zero, ProjectileType<Projectiles.Summon.HollowheartAlbion.Arondight>(), 0, 4, player.whoAmI, 0f);
				}


			}
			for (int i = 0; i < 50; i++)
			{
				Vector2 position = Vector2.Lerp(player.Center, player.GetModPlayer<WeaponPlayer>().arondightPosition, (float)i / 50);
				Dust d = Dust.NewDustPerfect(position, 92, null, 240, default(Color), 0.3f);
				d.fadeIn = 0.3f;
				d.noLight = true;
				d.noGravity = true;
				Vector2 position2 = Vector2.Lerp(player.Center, player.GetModPlayer<WeaponPlayer>().melusinePosition, (float)i / 50);
				Dust d2 = Dust.NewDustPerfect(position2, 71, null, 240, default(Color), 0.3f);
				d2.fadeIn = 0.3f;
				d2.noLight = true;
				d2.noGravity = true;
			}
			for (int i2 = 0; i2 < 50; i2++)
			{

			}
			base.HoldItem(player);
		}
		public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
		{
			// 
			// 60 frames = 1 second

		}

		public override bool? UseItem(Player player)
		{
			return true;
		}

		public override void AddRecipes()
		{
			CreateRecipe(1)
				.AddIngredient(ItemID.QueenSlimeHook, 1)
				.AddIngredient(ItemID.DefenderMedal, 10)
				.AddIngredient(ItemType<EssenceOfTheHollowheart>())
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
