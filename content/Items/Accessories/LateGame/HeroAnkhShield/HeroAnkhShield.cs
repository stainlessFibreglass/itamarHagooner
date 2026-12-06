using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace firstMod.content.Items.Accessories.LateGame.HeroAnkhShield
{
    public class HeroAnkhShield : ModItem
    {
        public override string Texture => "firstMod/content/Items/Accessories/LateGame/HeroAnkhShield/HeroAnkhShield";

        public override void SetDefaults()
        {
            Item.CloneDefaults(ItemID.HeroShield);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.noKnockback = true;
            player.fireWalk = true;
            player.hasPaladinShield = true;
            player.statDefense += 2;

            player.buffImmune[BuffID.Bleeding] = true;
            player.buffImmune[BuffID.Poisoned] = true;
            player.buffImmune[BuffID.Darkness] = true;
            player.buffImmune[BuffID.Cursed] = true;
            player.buffImmune[BuffID.Weak] = true;
            player.buffImmune[BuffID.BrokenArmor] = true;
            player.buffImmune[BuffID.Confused] = true;
            player.buffImmune[BuffID.Slow] = true;
            player.buffImmune[BuffID.Silenced] = true;
            player.buffImmune[BuffID.Chilled] = true;
            player.buffImmune[BuffID.Stoned] = true;
        }

        public override bool CanEquipAccessory(Player player, int slot, bool modded)
        {
            int frozenAnkhShield = ModContent.ItemType<global::firstMod.content.Items.Accessories.LateGame.FrozenAnkhShield.FrozenAnkhShield>();
            for (int i = 0; i < player.armor.Length; i++)
            {
                if (i != slot && player.armor[i].type == frozenAnkhShield)
                    return false;
            }

            return base.CanEquipAccessory(player, slot, modded);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.HeroShield)
                .AddIngredient(ItemID.AnkhShield)
                .AddTile(TileID.TinkerersWorkbench)
                .Register();
        }
    }

}
