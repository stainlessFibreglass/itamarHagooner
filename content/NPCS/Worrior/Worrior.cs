using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
// Import the Warrior's gear panel for the second conversation button.
using firstMod.UI;
// Import the player's saved Warrior equipment slots.
using firstMod.content.Players;


namespace firstMod.content.NPCS.Worrior
{

    public class Worrior : ModNPC
    {
       
        private const int HirePrice = 10000; // Set the price in copper units.

        public override string Texture => "Terraria/Images/NPC_19";

        public override bool CanTownNPCSpawn(int numTownNPCs)
        {
            // Allow the Warrior to spawn after any one of the three mechanical bosses is defeated.
            return NPC.downedMechBoss1 || NPC.downedMechBoss2 || NPC.downedMechBoss3;
        }

        public override void SetDefaults()
        {
            // Mark the NPC as a town resident before hiring.
            NPC.townNPC = true;
            NPC.friendly = true;
            NPC.width = 18;
            NPC.height = 40;
            NPC.damage = 20;
            NPC.defense = 20;
            NPC.lifeMax = 400;
            NPC.knockBackResist = 0.2f;
            NPC.aiStyle = 7;
            // Use the Arms Dealer's animation with the matching vanilla sprite.
            AnimationType = NPCID.ArmsDealer;
        }


        public override string GetChat()
        {
            return Language.GetTextValue($"Mods.{Mod.Name}.NPCs.Worrior.Chat.Line{Main.rand.Next(1, 4)}");
        }


        public override void SetChatButtons(ref string button, ref string button2)
        {
            // Show the localized hire action on the first conversation button.
            button = Language.GetTextValue($"Mods.{Mod.Name}.NPCs.Worrior.HireButton");
            // Show the localized gear-management action on the second conversation button.
            button2 = Language.GetTextValue($"Mods.{Mod.Name}.NPCs.Worrior.GearButton");
        }

        public override void OnChatButtonClicked(bool firstButton, ref string shopName)
        {
            // Open the gear panel when the player selects the second conversation button.
            if (!firstButton)
            {
                // Open the custom Warrior equipment interface.
                ModContent.GetInstance<WarriorGearUISystem>().OpenPanel();
                // Finish handling the gear button without starting a contract.
                return;
            }

            // Get the player who opened this NPC's conversation.
            Player player = Main.LocalPlayer;
            // Stop if this NPC is already hired or the player cannot afford the fee.
            if (NPC.ai[0] != 0f || !player.BuyItem(HirePrice))
            {
                // Leave the NPC available for a later hire attempt.
                return;
            }

            // Mark the NPC as hired.
            NPC.ai[0] = 1f;
            // Store the hiring player's index for companion behavior.
            NPC.ai[1] = player.whoAmI;
            // Mark that no boss has been engaged yet.
            NPC.ai[2] = -1f;
            // Remove town status while the NPC is on the contract.
            NPC.townNPC = false;
            // Disable town movement so companion AI can take over.
            NPC.aiStyle = -1;
            // Synchronize the hire state with other clients.
            NPC.netUpdate = true;
        }

        // Run companion behavior after the mercenary has been hired.
        public override void AI()
        {
            // Leave town behavior unchanged until the hire action succeeds.
            if (NPC.ai[0] != 1f)
            {
                // Skip companion movement while the NPC is still a town resident.
                return;
            }

            // Read the player index saved when the mercenary was hired.
            int ownerIndex = (int)NPC.ai[1];
            // End the contract if the hiring player is no longer available.
            if (ownerIndex < 0 || ownerIndex >= Main.maxPlayers || !Main.player[ownerIndex].active)
            {
                // Despawn this hired NPC.
                NPC.active = false;
                // Synchronize the despawn with other clients.
                NPC.netUpdate = true;
                // Stop processing the invalid contract.
                return;
            }

            // Get the active player who hired the mercenary.
            Player owner = Main.player[ownerIndex];
            // Read the hiring player's saved Warrior equipment.
            WarriorLoadoutPlayer loadout = owner.GetModPlayer<WarriorLoadoutPlayer>();
            // Keep the hired NPC alive while the contract is active.
            NPC.timeLeft = 750;
            // Apply the defense supplied by the three equipped armor pieces.
            NPC.defense = 20 + loadout.GearItems[WarriorLoadoutPlayer.HeadSlot].defense + loadout.GearItems[WarriorLoadoutPlayer.BodySlot].defense + loadout.GearItems[WarriorLoadoutPlayer.LegsSlot].defense;

            // Apply accessory effects only on the server or in single-player.
            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                // Check the seven accessory slots for compatible equipped items.
                for (int accessorySlot = WarriorLoadoutPlayer.AccessorySlot1; accessorySlot <= WarriorLoadoutPlayer.AccessorySlot7; accessorySlot++)
                {
                    // Read the accessory item assigned to this purchased slot.
                    Item accessory = loadout.GearItems[accessorySlot];
                    // Apply effects only for unlocked slots with an accessory compatibility hook.
                    if (loadout.UnlockedSlots[accessorySlot] && !accessory.IsAir && accessory.ModItem is IWarriorAccessory compatibleAccessory)
                    {
                        // Let the accessory mod update the hired Warrior's effects.
                        compatibleAccessory.UpdateWarriorAccessory(owner, NPC, accessory);
                    }
                }
            }

            // Read the boss already assigned to this mercenary, if one has been found.
            NPC boss = null;
            // Check whether a boss target was selected on an earlier update.
            if (NPC.ai[2] >= 0f)
            {
                // Convert the stored boss index to an integer NPC slot.
                int bossIndex = (int)NPC.ai[2];
                // End the contract when the engaged boss is no longer active.
                if (bossIndex >= Main.maxNPCs || !Main.npc[bossIndex].active || !Main.npc[bossIndex].boss)
                {
                    // Remove the mercenary after the first engaged boss is defeated.
                    EndContract();
                    // Stop processing the completed contract.
                    return;
                }

                // Keep targeting the same boss until it is defeated.
                boss = Main.npc[bossIndex];
            }
            else
            {
                // Search for a boss near the player who hired the mercenary.
                boss = FindNearbyBoss(owner);
                // Record the first boss that comes within the engagement radius.
                if (boss != null)
                {
                    // Store the target boss slot in synchronized NPC AI state.
                    NPC.ai[2] = boss.whoAmI;
                    // Synchronize the selected boss with other clients.
                    NPC.netUpdate = true;
                }
            }

            // Move toward the boss and fire when a boss has been engaged.
            if (boss != null)
            {
                // Stand to one side of the boss so the mercenary can shoot at range.
                Vector2 firingPosition = boss.Center + new Vector2(NPC.Center.X < boss.Center.X ? -360f : 360f, -8f);
                // Move the mercenary toward the firing position.
                MoveToward(firingPosition);
                // Face the boss rather than the movement destination.
                NPC.direction = boss.Center.X >= NPC.Center.X ? 1 : -1;
                // Match the sprite direction to the boss-facing direction.
                NPC.spriteDirection = NPC.direction;
                // Fire when the boss is within the mercenary's range.
                if (Vector2.DistanceSquared(NPC.Center, boss.Center) <= 1200f * 1200f)
                {
                    // Fire the equipped ranged weapon using its compatible ammunition.
                    FireAtBoss(boss, owner, loadout);
                }
            }
            else
            {
                // Follow behind the hiring player while waiting for a boss.
                MoveToward(owner.Center + new Vector2(-owner.direction * 60f, -8f));
            }
        }

        // Find the closest active boss within range of the hiring player.
        private NPC FindNearbyBoss(Player owner)
        {
            // Start with no selected boss.
            NPC closestBoss = null;
            // Limit acquisition to bosses within 2,200 pixels of the player.
            float closestDistanceSquared = 2200f * 2200f;
            // Check every active NPC slot for a nearby boss.
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                // Read the NPC currently occupying this slot.
                NPC candidate = Main.npc[i];
                // Skip inactive NPCs and NPCs that are not bosses.
                if (!candidate.active || !candidate.boss)
                {
                    // Continue searching the remaining NPC slots.
                    continue;
                }

                // Measure the candidate boss's distance from the hiring player.
                float distanceSquared = Vector2.DistanceSquared(owner.Center, candidate.Center);
                // Keep the nearest boss that is inside the engagement radius.
                if (distanceSquared < closestDistanceSquared)
                {
                    // Save the new nearest boss distance.
                    closestDistanceSquared = distanceSquared;
                    // Save the new nearest boss.
                    closestBoss = candidate;
                }
            }

            // Return the nearest boss, or null if none is close enough.
            return closestBoss;
        }

        // Fire the equipped ranged weapon toward the engaged boss.
        private void FireAtBoss(NPC boss, Player owner, WarriorLoadoutPlayer loadout)
        {
            // Reduce the remaining shot cooldown once per update.
            if (NPC.localAI[0] > 0f)
            {
                // Decrease the cooldown by one game tick.
                NPC.localAI[0]--;
                // Wait for the cooldown before firing again.
                return;
            }

            // Let the server or single-player instance create the projectile.
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                // Avoid duplicate projectile creation on multiplayer clients.
                return;
            }

            // Read the ranged weapon assigned to the Warrior.
            Item weapon = loadout.GearItems[WarriorLoadoutPlayer.WeaponSlot];
            // Read the ammunition assigned to the Warrior.
            Item ammo = loadout.GearItems[WarriorLoadoutPlayer.AmmoSlot];
            // Stop if the weapon slot has not been purchased or no weapon is equipped.
            if (!loadout.UnlockedSlots[WarriorLoadoutPlayer.WeaponSlot] || weapon.IsAir)
            {
                // Wait until the player equips a ranged weapon.
                return;
            }

            // Require the selected ammunition to match weapons that consume ammo.
            if (weapon.useAmmo != 0 && (ammo.IsAir || ammo.ammo != weapon.useAmmo || ammo.stack <= 0))
            {
                // Wait until the player equips compatible ammunition.
                return;
            }

            // Determine whether this weapon uses the ammunition slot.
            bool usesAmmo = weapon.useAmmo != 0;
            // Use an empty item for weapons that do not consume ammunition.
            Item ammoForShot = usesAmmo ? ammo : new Item();
            // Select the weapon's default projectile type.
            int projectileType = weapon.shoot;
            // Let compatible ammunition replace the weapon's default projectile.
            if (usesAmmo && ammo.shoot > ProjectileID.None)
            {
                // Use the projectile configured by the ammunition item.
                projectileType = ammo.shoot;
            }

            // Stop if a standard weapon has no projectile and no custom weapon hook.
            if (projectileType <= ProjectileID.None && weapon.ModItem is not IWarriorWeapon)
            {
                // Leave ammunition untouched when this weapon cannot fire.
                return;
            }

            // Calculate the direction from the mercenary to the boss.
            Vector2 firingVelocity = boss.Center - NPC.Center;
            // Use the Warrior's facing direction if the boss overlaps his center.
            if (firingVelocity == Vector2.Zero)
            {
                // Create a non-zero fallback aiming direction.
                firingVelocity = new Vector2(NPC.direction == 0 ? 1 : NPC.direction, 0f);
            }
            // Normalize the aim direction before applying the bullet speed.
            firingVelocity.Normalize();
            // Add ammunition speed to the equipped weapon's projectile speed.
            float projectileSpeed = weapon.shootSpeed + (usesAmmo ? ammo.shootSpeed : 0f);
            // Supply a usable fallback speed for weapons without a configured speed.
            if (projectileSpeed <= 0f)
            {
                // Use a standard ranged projectile speed when the item provides none.
                projectileSpeed = 12f;
            }
            // Apply the selected projectile speed to the aim direction.
            firingVelocity *= projectileSpeed;
            // Add ammunition damage to the weapon's base damage.
            int projectileDamage = weapon.damage + (usesAmmo ? ammo.damage : 0);
            // Add ammunition knockback to the weapon's base knockback.
            float projectileKnockback = weapon.knockBack + (usesAmmo ? ammo.knockBack : 0f);
            // Create the source that identifies the Warrior as the firing entity.
            var source = NPC.GetSource_FromAI();

            // Use the weapon mod's custom Warrior behavior when it implements the compatibility contract.
            if (weapon.ModItem is IWarriorWeapon customWeapon)
            {
                // Delegate custom projectile and weapon effects to the compatible modded weapon.
                customWeapon.ShootForWarrior(owner, NPC, boss, weapon, ammoForShot, source, firingVelocity, projectileDamage, projectileKnockback);
            }
            else
            {
                // Spawn the selected standard projectile for the hiring player.
                Projectile.NewProjectile(source, NPC.Center, firingVelocity, projectileType, projectileDamage, projectileKnockback, owner.whoAmI);
            }

            // Consume one compatible ammunition item after a successful firing action.
            if (usesAmmo)
            {
                // Decrease the equipped ammunition stack by one.
                ammo.stack--;
                // Remove the ammo item when its stack is empty.
                if (ammo.stack <= 0)
                {
                    // Clear the exhausted ammunition slot.
                    ammo.TurnToAir();
                }

                // Synchronize the remaining ammo stack with multiplayer clients.
                if (Main.netMode == NetmodeID.Server)
                {
                    // Send the changed loadout to all connected clients.
                    ModContent.GetInstance<global::firstMod.firstMod>().SendWarriorLoadout(owner);
                }
            }

            // Use the weapon's configured use time as its firing cooldown.
            NPC.localAI[0] = weapon.useTime > 0 ? weapon.useTime : 7f;
        }

        // End the hired contract after the engaged boss has been defeated.
        private void EndContract()
        {
            // Deactivate the companion NPC.
            NPC.active = false;
            // Synchronize the contract ending with other clients.
            NPC.netUpdate = true;
        }

        // Move the companion toward the requested world position.
        private void MoveToward(Vector2 destination)
        {
            // Measure how far the NPC is from its current movement destination.
            Vector2 difference = destination - NPC.Center;
            // Teleport the mercenary nearby if it has fallen too far behind.
            if (difference.LengthSquared() > 900f * 900f)
            {
                // Place the mercenary at the destination beside its target.
                NPC.Center = destination;
                // Clear leftover velocity after teleporting.
                NPC.velocity = Vector2.Zero;
                // Synchronize the teleport with other clients.
                NPC.netUpdate = true;
                // Skip normal movement for this tick.
                return;
            }

            // Face the destination horizontally.
            NPC.direction = difference.X >= 0f ? 1 : -1;
            // Match the sprite direction to the NPC's facing direction.
            NPC.spriteDirection = NPC.direction;
            // Accelerate toward the destination when it is not close horizontally.
            if (difference.X > 24f || difference.X < -24f)
            {
                // Smoothly approach the target horizontal speed.
                NPC.velocity.X = MathHelper.Lerp(NPC.velocity.X, difference.X > 0f ? 4f : -4f, 0.12f);
            }
            else
            {
                // Slow down when the NPC reaches its horizontal destination.
                NPC.velocity.X *= 0.8f;
            }

            // Jump when a tile blocks the NPC or the destination is above a ledge.
            if (NPC.collideX || (difference.Y < -NPC.height && NPC.collideY))
            {
                // Apply an upward jump impulse.
                NPC.velocity.Y = -6f;
            }

            // Apply gravity and cap the downward fall speed.
            NPC.velocity.Y = MathHelper.Min(NPC.velocity.Y + 0.3f, 10f);
        }
    }
}
