using firstMod.content.Items.Accessories.EarlyGame.FrogJumper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace firstMod.content.Items.Accessories.LateGame.frogninjagear
{
    public class FrogNinjaGear : ModItem
    {
        public override string Texture => "firstMod/content/Items/Accessories/LateGame/FrogNinjaGear/FrogNinjaGear";

        public override void SetDefaults()
        {
            Item.CloneDefaults(ItemID.MasterNinjaGear);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.blackBelt = true;
            player.dashType = 2;
            player.spikedBoots = 2;
            player.GetModPlayer<FrogJumperPlayer>().frogJumperEquipped = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<FrogJumper>()
                .AddIngredient(ItemID.MasterNinjaGear)
                .AddTile(TileID.TinkerersWorkbench)
                .Register();
        }
    }

}
