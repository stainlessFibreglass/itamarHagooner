using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using firstMod.Common.Base;
using firstMod.content.Projectiles;

namespace firstMod.content.Items.Weapons.Meele.Superrang
{
    public class Superrang : BaseBoomerangItem
    {
        public override void SetDefaults()
        {
            SetBoomerangDefaults(
                damage: 87,
                armorPenetration: 6,
                knockback: 7.6f,
                useTimeAndAnimation: 12, // lowered from 16 to fire faster
                shootSpeed: 12f, // increased slightly for a snappier throw
                rarity: ItemRarityID.Orange,
                sellValue: Item.sellPrice(gold: 5),
                boomerangProjectileType: ModContent.ProjectileType<SuperrangProjectile>(),
                scale: 0.9f
            );
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.ChlorophyteBar, 15)
                .AddIngredient(ItemID.Flamarang, 1)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}