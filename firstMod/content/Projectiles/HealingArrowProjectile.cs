using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace firstMod.content.Projectiles
{
    public class HealingArrowProjectile : ModProjectile
    {
        public override string Texture => "firstMod/content/Items/Weapons/Ranged/HealingArrow/HealingArrow";
        public override void SetStaticDefaults()
        {

        }

        public override void SetDefaults()
        {
            Projectile.width = 14;
            Projectile.height = 14;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.aiStyle = 1; 
            AIType = ProjectileID.WoodenArrowFriendly;
            Projectile.tileCollide = true;

        }


        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {

            Player player = Main.player[Projectile.owner];
            int healAmount = 5; 

            if (player != null && player.active)
            {
                
                if (player.whoAmI == Main.myPlayer || Main.netMode != NetmodeID.MultiplayerClient)
                {
                    player.statLife += healAmount;
                    if (player.statLife > player.statLifeMax2)
                        player.statLife = player.statLifeMax2;
                    player.HealEffect(healAmount);
                    SoundEngine.PlaySound(SoundID.Item29, player.position);
                }

                
            }
        }
    }
}
