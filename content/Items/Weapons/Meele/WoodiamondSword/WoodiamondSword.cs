using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using Terraria.ID;
using Terraria;
using Terraria.Audio;
namespace firstMod.content.Items.Weapons.Meele.WoodiamondSword
{
    internal class WoodiamondSword : ModItem
    {
        public override void SetDefaults()
        {
            Item.Size = new Microsoft.Xna.Framework.Vector2(32, 32);

            Item.DamageType = DamageClass.Melee;
            Item.damage = 20;
            Item.knockBack = 4.4f;

            Item.UseSound = SoundID.Item1;
            Item.useStyle = ItemUseStyleID.Swing;

            Item.useAnimation = 15;
            Item.useTime = 18;

            Item.scale = 1.6f;

            Item.rare = ItemRarityID.Green;
            Item.value = Item.sellPrice(silver: 50);
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.WoodenSword, 1)
                .AddIngredient(ItemID.Diamond, 4)
                .AddIngredient(ItemID.IronBar, 4)
                .AddTile(TileID.WorkBenches)
                .Register();

            CreateRecipe()
                .AddIngredient(ItemID.WoodenSword, 1)
                .AddIngredient(ItemID.Diamond, 4)
                .AddIngredient(ItemID.LeadBar, 4)
                .AddTile(TileID.WorkBenches)
                .Register();
        }

        public override void MeleeEffects(Player player, Rectangle hitbox)
        {
            if (Main.rand.NextBool(3))
            {
                int d = Dust.NewDust(hitbox.TopLeft(), hitbox.Width, hitbox.Height, DustID.GemDiamond);
                Dust dust = Main.dust[d];
                dust.noGravity = true;
            }
        }
        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (hit.Crit)
            {
                for (int i = 0; i < 5; i++)
                {
                    Dust dust = Dust.NewDustPerfect(target.Center, DustID.GemDiamond, Main.rand.NextVector2Circular(5f, 5f));
                }
                SoundEngine.PlaySound(SoundID.Item27, target.Center);
            }
        }
        
    }
}
