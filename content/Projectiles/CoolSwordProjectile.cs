using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace firstMod.content.Projectiles
{
    public class CoolSwordProjectile : ModProjectile
    {

        public override string Texture => "FirstMod/content/Items/Weapons/Meele/CoolSword/CoolSwordProjectile";

        public override void SetStaticDefaults()
        {

        }

        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.aiStyle = 0;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 35; 
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.scale = 1.4f;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            if (Main.rand.NextBool(3))
            {
                Dust.NewDustPerfect(Projectile.Center, DustID.GemDiamond, Main.rand.NextVector2Circular(2f, 2f));
            }
        }
    }
}
