using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace firstMod.content.Players
{
    public class CoolSwordPlayer : ModPlayer
    {
        internal bool pendingProjectile;
        internal int pendingType;
        internal int pendingDamage;
        internal float pendingKnockback;

        public override void PostUpdate()
        {
            if (pendingProjectile && Player.itemAnimation <= 1)
            {
                Vector2 muzzle = Player.Center;
                Vector2 target = Main.MouseWorld;
                Vector2 direction = target - muzzle;
                if (direction == Vector2.Zero)
                    direction = Player.DirectionTo(muzzle + new Vector2(Player.direction * 16, 0));
                direction.Normalize();
                Vector2 projVelocity = direction * Player.HeldItem.shootSpeed;

                var src = new EntitySource_ItemUse(Player, Player.HeldItem);
                Projectile.NewProjectile(src, muzzle, projVelocity, pendingType, pendingDamage, pendingKnockback, Player.whoAmI);

                pendingProjectile = false;
            }
        }
    }
}
