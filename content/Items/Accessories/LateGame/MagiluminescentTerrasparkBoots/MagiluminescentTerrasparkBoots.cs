using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace firstMod.content.Items.Accessories.LateGame.MagiluminescentTerrasparkBoots
{
    public class MagiluminescentTerrasparkBoots : ModItem
    {
        public override string Texture => "firstMod/content/Items/Accessories/LateGame/MagiluminescentTerrasparkBoots/MagiluminescentTerrasparkBoots";

        public override void SetDefaults()
        {
            Item.CloneDefaults(ItemID.TerrasparkBoots);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.accRunSpeed = 6.75f;
            player.rocketBoots = 3;
            player.moveSpeed += 0.34f;
            player.iceSkate = true;
            player.waterWalk = true;
            player.fireWalk = true;
            player.lavaRose = true;
            player.lavaMax += 420;
            player.lavaTime = player.lavaMax;
            player.noFallDmg = true;

            Lighting.AddLight(player.Center, 5.45f, 5.45f, 5.45f);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Magiluminescence)
                .AddIngredient(ItemID.TerrasparkBoots)
                .AddTile(TileID.TinkerersWorkbench)
                .Register();
        }
    }
}
