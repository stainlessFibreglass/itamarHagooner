using firstMod.content.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace firstMod.content.Items.Weapons.Ranged.HealingArrow
{
    public class HealingArrow : ModItem
    {
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("Healing Arrow");
            // Tooltip.SetDefault("An arrow that heals the shooter on hit");
            Item.ResearchUnlockCount = 99;
        }

        public override void SetDefaults()
        {
            Item.width = 14;
            Item.height = 32;
            Item.maxStack = 999;
            Item.consumable = true;
            Item.damage = 6; // damage dealt to enemies
            Item.DamageType = DamageClass.Ranged;
            Item.knockBack = 2f;
            Item.value = Item.buyPrice(0, 0, 1, 0);
            Item.rare = ItemRarityID.White;
            Item.shoot = ModContent.ProjectileType<HealingArrowProjectile>();
            Item.shootSpeed = 5.5f;
            Item.ammo = AmmoID.Arrow; // this item is an arrow
            Item.scale = 1.5f;
        }
        public override void AddRecipes()
        {
            CreateRecipe(15)
                .AddIngredient(ItemID.JestersArrow, 15)
                .AddIngredient(ItemID.Mushroom, 5)
                .AddTile(TileID.HeavyWorkBench)
                .Register();
        }
    }
}
