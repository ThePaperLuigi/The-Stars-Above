namespace StarsAbove.Projectiles.Bosses.GoddessOfMemory
{
    public class FirstAndFinalStarfarerPlantera : GoddessOfMemoryPlantera
    {
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.timeLeft = 600;
        }
    }
}
