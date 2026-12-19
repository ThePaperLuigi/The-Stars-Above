using Terraria;

namespace StarsAbove.Buffs
{
    public class InvincibilityNoFlash : Invincibility
    {
        public override void Update(Player player, ref int buffIndex)
        {
            base.Update(player, ref buffIndex);
            player.immuneNoBlink = true;
            player.immuneAlpha = 0;
        }
    }
}
