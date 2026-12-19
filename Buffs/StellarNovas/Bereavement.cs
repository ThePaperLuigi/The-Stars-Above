using System;
using Microsoft.Xna.Framework;
using StarsAbove.Systems;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace StarsAbove.Buffs.StellarNovas
{
    public class Bereavement : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = true;
            Main.debuff[Type] = false;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            int stacks = player.GetModPlayer<WeaponPlayer>().BereavementStacks;
            player.GetDamage(DamageClass.Generic) += stacks * 0.04f;
            player.statDefense += stacks * 2;
            player.statLifeMax2 += stacks * 10;

            int dustStacks = Math.Min(stacks, WeaponPlayer.BereavementStacksMax);
            if (Main.dedServ || dustStacks <= 0 || Main.rand.Next(WeaponPlayer.BereavementStacksMax) >= dustStacks)
            {
                return;
            }

            if (player.velocity.Y == 0f && Collision.SolidCollision(player.position + Vector2.UnitY * player.gravDir, player.width, player.height, true))
            {
                Vector2 floorPosition = player.Center + new Vector2(-player.width, player.height * 0.5f * player.gravDir);
                for (int i = 0; i < dustStacks; i++)
                {
                    Dust dust = Main.dust[Dust.NewDust(floorPosition, player.width * 2 - 3, 0, DustID.GemAmethyst, 0f,
                        Main.rand.Next(-5, -2) * player.gravDir, 150, default, 0.3f)];
                    dust.fadeIn = 0.3f;
                    dust.noGravity = true;
                }
            }
            else
            {
                for (int i = 0; i < (dustStacks + 1) / 2; i++)
                {
                    Vector2 offset = Vector2.UnitX.RotatedBy(Main.rand.NextFloat(MathHelper.TwoPi)) * 30f;
                    Dust dust = Dust.NewDustPerfect(player.Center + offset, DustID.GemAmethyst, player.velocity, 200, default, 0.7f);
                    dust.fadeIn = 0.0001f;
                    dust.noGravity = true;
                }
            }
        }

        public override void ModifyBuffText(ref string buffName, ref string tip, ref int rare)
        {
            tip += $"\n{Main.LocalPlayer.GetModPlayer<WeaponPlayer>().BereavementStacks}/{WeaponPlayer.BereavementStacksMax}";
        }
    }
}
