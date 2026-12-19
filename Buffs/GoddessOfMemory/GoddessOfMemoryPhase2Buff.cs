using Terraria;
using Terraria.ModLoader;

namespace StarsAbove.Buffs.GoddessOfMemory
{
    public class GoddessOfMemoryPhase2Buff : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = true;
            Main.debuff[Type] = false;
        }
    }
}
