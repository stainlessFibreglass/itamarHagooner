using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace firstMod.Common.Base
{
    public abstract class BaseBoomerangItem : ModItem
    {
        protected void SetBoomerangDefaults(int damage, int armorPenetration, float knockback, int useTimeAndAnimation, float shootSpeed, int rarity, int sellValue, int boomerangProjectileType, float scale = 1f)
        {
            Item.damage = damage;
            Item.DamageType = DamageClass.Melee;
            Item.knockBack = knockback;
            Item.useTime = useTimeAndAnimation;
            Item.useAnimation = useTimeAndAnimation;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTurn = true;
            Item.noMelee = true;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item1;
            Item.shoot = boomerangProjectileType;
            Item.shootSpeed = shootSpeed;
            Item.rare = rarity;
            Item.value = sellValue;
            Item.scale = scale;
            Item.ArmorPenetration = armorPenetration;
        }
    }
}