using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using Terraria.ID;
using Terraria;
using Terraria.Audio;
namespace firstMod.content.Items.Weapons.Meele.SwordOfTheForrest
{
    internal class SwordOfTheForrest : ModItem
    {
        public override void SetDefaults()
        {
            Item.Size = new Microsoft.Xna.Framework.Vector2(32, 32);

            Item.DamageType = DamageClass.Melee;
            Item.damage = 11;
            Item.knockBack = 2.5f;

            Item.UseSound = SoundID.Item1;
            Item.useStyle = ItemUseStyleID.Swing;

            Item.useAnimation = 15;
            Item.useTime = 128;

            Item.scale = 1.4f;

        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.WoodenSword, 1)
                .AddIngredient(ItemID.Mushroom, 10)
                .AddIngredient(ItemID.Daybloom, 2)
                .AddIngredient(ItemID.Moonglow, 2)
                .AddTile(TileID.WorkBenches)
                .Register();
        }


        public override void MeleeEffects(Player player, Rectangle hitbox)
        {
            if (Main.rand.NextBool(3)){ 
                    int d = Dust.NewDust(hitbox.TopLeft(), hitbox.Width, hitbox.Height, DustID.GrassBlades);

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
                    Dust.NewDustPerfect(target.Center, DustID.GrassBlades, Main.rand.NextVector2Circular(5f, 5f));
                }
                SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact, target.Center);

                Item.NewItem(player.GetSource_OnHit(target), target.getRect(), ModContent.ItemType<HealingMushroom>());
            }
        }
    }
    public class HealingMushroom : ModItem
    {
        public override string Texture => $"Terraria/Images/Item_{ItemID.Mushroom}";
        public override void SetDefaults()
        {
            Item.Size = new Vector2(12, 12);
            
            Item.scale = 0.4f;
        }
        public override bool OnPickup(Player player)
        {
            player.Heal(6);

            return false;
        }
    }
}
