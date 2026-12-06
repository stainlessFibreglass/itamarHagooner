using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace firstMod.Common.Base
{
    // Adds crafting recipes for the mod.
    public class CraftingRecepies : ModSystem
    {
        public override void AddRecipes()
        {
            // Wooden Boomerang: craftable with 10 Wood at a Work Bench
            Recipe recipe = Recipe.Create(ItemID.WoodenBoomerang);
            recipe.AddIngredient(ItemID.Wood, 10);
            recipe.AddTile(TileID.WorkBenches);
            recipe.Register();
        }
    }
}
