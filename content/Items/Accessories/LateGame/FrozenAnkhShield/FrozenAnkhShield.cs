using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace firstMod.content.Items.Accessories.LateGame.FrozenAnkhShield
{
    public class FrozenAnkhShield : ModItem
    {
        public override string Texture => "firstMod/content/Items/Accessories/LateGame/FrozenAnkhShield/FrozenAnkhShield";

        public override void SetDefaults()
        {
            Item.CloneDefaults(ItemID.FrozenShield);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.noKnockback = true;
            player.fireWalk = true;
            player.hasPaladinShield = true;
            player.statDefense += 1;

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

            if (player.statLife <= player.statLifeMax2 / 2)
                player.endurance += 0.25f;
        }

        public override bool CanEquipAccessory(Player player, int slot, bool modded)
        {
            int heroAnkhShield = ModContent.ItemType<global::firstMod.content.Items.Accessories.LateGame.HeroAnkhShield.HeroAnkhShield>();
            for (int i = 0; i < player.armor.Length; i++)
            {
                if (i != slot && player.armor[i].type == heroAnkhShield)
                    return false;
            }

            return base.CanEquipAccessory(player, slot, modded);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.FrozenShield)
                .AddIngredient(ItemID.AnkhShield)
                .AddTile(TileID.TinkerersWorkbench)
                .Register();
        }
    }
}
