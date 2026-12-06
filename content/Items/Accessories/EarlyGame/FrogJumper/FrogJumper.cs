using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace firstMod.content.Items.Accessories.EarlyGame.FrogJumper
{
    public class FrogJumper : ModItem
    {
        public override string Texture => "firstMod/content/Items/Accessories/EarlyGame/FrogJumper/FrogJump";
        public override void SetStaticDefaults()
        {

        }

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 26;
            Item.accessory = true;
            Item.value = Item.buyPrice(silver: 50);
            Item.rare = ItemRarityID.Blue;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetModPlayer<FrogJumperPlayer>().frogJumperEquipped = true;
        }
    }


    public class FrogJumperPlayer : ModPlayer
    {
        internal bool frogJumperEquipped = false;

        public override void ResetEffects()
        {
            frogJumperEquipped = false;
        }

        public override void PostUpdate()
        {
            if (!frogJumperEquipped)
                return;

            // Iterate player's projectiles and kill any grappling hook projectile that has stopped moving
            // without changing player velocity so momentum is preserved.
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile proj = Main.projectile[i];
                if (!proj.active)
                    continue;

                if (proj.owner != Player.whoAmI)
                    continue;

                // Most hooks in vanilla use aiStyle 7. This is a broad check that should catch normal hooks.
                if (proj.aiStyle == 7)
                {
                    // Wait until the hook has stopped AND the player has reached the hook's end.
                    // This avoids cancelling immediately when the hook first attaches to a tile
                    // and instead cancels once the player reaches the endpoint, preserving momentum.
                    const float stopVelocitySq = 0.25f; // speed^2 threshold (speed < 0.5)
                    const float reachDistance = 20f; // pixels
                    if (proj.velocity.LengthSquared() < stopVelocitySq)
                    {
                        float distSq = Vector2.DistanceSquared(proj.Center, Player.Center);
                        if (distSq <= reachDistance * reachDistance)
                        {
                            proj.Kill();
                        }
                    }
                }
            }
        }
    }
}
