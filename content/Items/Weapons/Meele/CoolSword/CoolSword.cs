using firstMod.content.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.DataStructures;
using firstMod.content.Players;
namespace firstMod.content.Items.Weapons.Meele.CoolSword   
{
    internal class CoolSword : ModItem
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
            Item.useTime = 15;

            Item.scale = 2.3f;

            Item.rare = ItemRarityID.Green;
            Item.value = Item.sellPrice(silver: 50);

            Item.shoot = ModContent.ProjectileType<CoolSwordProjectile>();
            Item.shootSpeed = 16f; 

        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            var modPlayer = player.GetModPlayer<CoolSwordPlayer>();
            modPlayer.pendingProjectile = true;
            modPlayer.pendingType = type;
            modPlayer.pendingDamage = damage;
            modPlayer.pendingKnockback = knockback;

            return false;
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.WoodenSword, 1)
                .AddIngredient(ItemID.DemoniteBar, 6)
                .AddIngredient(ItemID.GoldBar, 10)
                .AddTile(TileID.Anvils)
                .Register();

            CreateRecipe()
                .AddIngredient(ItemID.WoodenSword, 1)
                .AddIngredient(ItemID.DemoniteBar, 6)
                .AddIngredient(ItemID.PlatinumBar, 10)
                .AddTile(TileID.Anvils)
                .Register();

            CreateRecipe()
                .AddIngredient(ItemID.WoodenSword, 1)
                .AddIngredient(ItemID.CrimtaneBar, 6)
                .AddIngredient(ItemID.GoldBar, 10)
                .AddTile(TileID.Anvils)
                .Register();

            CreateRecipe()
                .AddIngredient(ItemID.WoodenSword, 1)
                .AddIngredient(ItemID.CrimtaneBar, 6)
                .AddIngredient(ItemID.PlatinumBar, 10)
                .AddTile(TileID.Anvils)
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