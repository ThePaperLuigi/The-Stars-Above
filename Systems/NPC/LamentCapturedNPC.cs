using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StarsAbove.Projectiles.StellarNovas.LamentMournDespair;
using Terraria;
using Terraria.ModLoader;

namespace StarsAbove.Systems
{
    public class LamentCapturedNPC : GlobalNPC
    {
        public override bool InstancePerEntity => true;
        private int projectileIndex = -1;
        private int projectileIdentity;
        private int projectileOwner;
        private bool? dontTakeDamageBeforeCapture;

        internal bool TryCapture(NPC npc, Projectile projectile)
        {
            if (TryGetCoffin(out Projectile coffin) && coffin.whoAmI != projectile.whoAmI)
            {
                return false;
            }
            projectileIndex = projectile.whoAmI;
            projectileIdentity = projectile.identity;
            projectileOwner = projectile.owner;
            dontTakeDamageBeforeCapture ??= npc.dontTakeDamage;
            npc.dontTakeDamage = true;
            return true;
        }

        private bool TryGetCoffin(out Projectile coffin)
        {
            coffin = projectileIndex >= 0 && projectileIndex < Main.maxProjectiles ? Main.projectile[projectileIndex] : null;
            return coffin != null && coffin.active && coffin.owner == projectileOwner && coffin.identity == projectileIdentity && coffin.ModProjectile is LamentCoffin;
        }

        public override bool PreAI(NPC npc)
        {
            if (!TryGetCoffin(out Projectile coffin))
            {
                if (dontTakeDamageBeforeCapture is bool dontTakeDamage)
                {
                    npc.dontTakeDamage = dontTakeDamage;
                    dontTakeDamageBeforeCapture = null;
                }
                return true;
            }
            npc.dontTakeDamage = true;
            npc.Center = coffin.Center;
            npc.velocity = Vector2.Zero;
            return false;
        }

        public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            return !TryGetCoffin(out _);
        }

        public override bool? DrawHealthBar(NPC npc, byte hbPosition, ref float scale, ref Vector2 position)
        {
            return TryGetCoffin(out _) ? false : null;
        }

        public override bool CanHitPlayer(NPC npc, Player target, ref int cooldownSlot)
        {
            return !TryGetCoffin(out _);
        }

        public override bool CanHitNPC(NPC npc, NPC target)
        {
            return !TryGetCoffin(out _);
        }

        public override bool CanBeHitByNPC(NPC npc, NPC attacker)
        {
            return !TryGetCoffin(out _);
        }

        public override bool? CanBeHitByItem(NPC npc, Player player, Item item)
        {
            return TryGetCoffin(out _) ? false : null;
        }

        public override bool? CanBeHitByProjectile(NPC npc, Projectile projectile)
        {
            return TryGetCoffin(out _) ? false : null;
        }

        public override void UpdateLifeRegen(NPC npc, ref int damage)
        {
            if (TryGetCoffin(out _))
            {
                npc.lifeRegen = 0;
                damage = 0;
            }
        }
    }
}
