using Terraria;
using Terraria.ModLoader;

namespace firstMod.Common.Base
{
    public abstract class BaseBoomerangProjectile : ModProjectile
    {
        protected void SetBoomerangDefaults(int vanillaAIType, int width, int height, float scale = 1f, int penetrate = -1)
        {
            Projectile.CloneDefaults(vanillaAIType);
            AIType = vanillaAIType;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.width = width;
            Projectile.height = height;
            Projectile.scale = scale;
            Projectile.penetrate = penetrate;
        }

    }
}