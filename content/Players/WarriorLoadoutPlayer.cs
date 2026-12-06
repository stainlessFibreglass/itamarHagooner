// Import player and item data types.
using Terraria;
// Import item damage classes and equipment identifiers.
using Terraria.ID;
// Import the Warrior weapon compatibility contract.
using firstMod.content.NPCS.Worrior;
// Import tModLoader player extensions.
using Terraria.ModLoader;
// Import item serialization helpers for persistent modded gear.
using Terraria.ModLoader.IO;

// Keep the Warrior's purchased gear with the player's saved character.
namespace firstMod.content.Players
{
    // Store the Warrior's unlocked equipment slots and their items for one player.
    public class WarriorLoadoutPlayer : ModPlayer
    {
        // Identify the head armor slot in the Warrior gear arrays.
        public const int HeadSlot = 0;
        // Identify the body armor slot in the Warrior gear arrays.
        public const int BodySlot = 1;
        // Identify the leg armor slot in the Warrior gear arrays.
        public const int LegsSlot = 2;
        // Identify the ranged weapon slot in the Warrior gear arrays.
        public const int WeaponSlot = 3;
        // Identify the ammunition slot in the Warrior gear arrays.
        public const int AmmoSlot = 4;
        // Identify the first of seven separately purchasable accessory slots.
        public const int AccessorySlot1 = 5;
        // Identify the second separately purchasable accessory slot.
        public const int AccessorySlot2 = 6;
        // Identify the third separately purchasable accessory slot.
        public const int AccessorySlot3 = 7;
        // Identify the fourth separately purchasable accessory slot.
        public const int AccessorySlot4 = 8;
        // Identify the fifth separately purchasable accessory slot.
        public const int AccessorySlot5 = 9;
        // Identify the sixth separately purchasable accessory slot.
        public const int AccessorySlot6 = 10;
        // Identify the seventh separately purchasable accessory slot.
        public const int AccessorySlot7 = 11;
        // Store the number of purchasable Warrior gear slots.
        public const int GearSlotCount = 12;

        // Track the permanent slot unlocks for this character.
        public bool[] UnlockedSlots { get; } = new bool[GearSlotCount];
        // Hold the armor, weapon, and ammunition assigned to the Warrior.
        public Item[] GearItems { get; } = new Item[GearSlotCount];

        // Return whether the requested equipment slot has been permanently purchased.
        public bool IsSlotUnlocked(int slot)
        {
            // Reject invalid slot indexes before reading the unlock array.
            if (slot < 0 || slot >= GearSlotCount)
            {
                // Report that an out-of-range slot is not unlocked.
                return false;
            }

            // Return the saved purchase state for the requested slot.
            return UnlockedSlots[slot];
        }

        // Purchase one permanent gear slot using the requested platinum price.
        public bool TryPurchaseSlot(int slot)
        {
            // Reject invalid slots and previously purchased slots.
            if (slot < 0 || slot >= GearSlotCount || UnlockedSlots[slot])
            {
                // Leave the player's coins and unlocks unchanged.
                return false;
            }

            // Read the fixed purchase price assigned to this gear slot.
            int price = GetSlotPrice(slot);
            // Stop if the player cannot afford the permanent slot purchase.
            if (!Player.BuyItem(price))
            {
                // Keep the slot locked when payment fails.
                return false;
            }

            // Permanently unlock the purchased slot for this character.
            UnlockedSlots[slot] = true;
            // Report that the purchase succeeded.
            return true;
        }

        // Return the price assigned to an armor, weapon, ammo, or accessory slot.
        public static int GetSlotPrice(int slot)
        {
            // Charge 30 platinum for the ranged weapon slot.
            if (slot == WeaponSlot)
            {
                // Return the weapon-slot purchase price.
                return Item.buyPrice(platinum: 30);
            }

            // Charge the requested fixed price for each individual accessory slot.
            switch (slot)
            {
                // Return the first accessory slot's 1-platinum price.
                case AccessorySlot1:
                    return Item.buyPrice(platinum: 1);
                // Return the second accessory slot's 3-platinum price.
                case AccessorySlot2:
                    return Item.buyPrice(platinum: 3);
                // Return the third accessory slot's 5-platinum price.
                case AccessorySlot3:
                    return Item.buyPrice(platinum: 5);
                // Return the fourth accessory slot's 10-platinum price.
                case AccessorySlot4:
                    return Item.buyPrice(platinum: 10);
                // Return the fifth accessory slot's 30-platinum price.
                case AccessorySlot5:
                    return Item.buyPrice(platinum: 30);
                // Return the sixth accessory slot's 50-platinum price.
                case AccessorySlot6:
                    return Item.buyPrice(platinum: 50);
                // Return the seventh accessory slot's 100-platinum price.
                case AccessorySlot7:
                    return Item.buyPrice(platinum: 100);
                // Return the existing 10-platinum price for armor and ammo slots.
                default:
                    return Item.buyPrice(platinum: 10);
            }
        }

        // Swap an inventory item with an unlocked Warrior gear slot.
        public bool TrySwapGearWithInventory(int gearSlot, int inventorySlot)
        {
            // Reject invalid gear or player-inventory indexes.
            if (gearSlot < 0 || gearSlot >= GearSlotCount || inventorySlot < 0 || inventorySlot >= Player.inventory.Length)
            {
                // Leave all items unchanged for invalid indexes.
                return false;
            }

            // Reject item transfers into slots that have not been purchased.
            if (!UnlockedSlots[gearSlot])
            {
                // Leave locked slots and the player's inventory unchanged.
                return false;
            }

            // Read the item the player wants to place in the Warrior slot.
            Item incomingItem = Player.inventory[inventorySlot];
            // Read the item that will be returned to the player's inventory.
            Item currentGearItem = GearItems[gearSlot];
            // Reject equipment that does not match the selected slot.
            if (!CanPlaceItemInSlot(gearSlot, incomingItem))
            {
                // Keep the existing gear and inventory item in place.
                return false;
            }

            // Keep the current ammunition compatible when replacing the weapon.
            if (gearSlot == WeaponSlot && !GearItems[AmmoSlot].IsAir && !incomingItem.IsAir && incomingItem.useAmmo != GearItems[AmmoSlot].ammo)
            {
                // Require the player to remove or replace incompatible ammunition first.
                return false;
            }

            // Store the current gear item before replacing its slot.
            GearItems[gearSlot] = incomingItem;
            // Return the previous gear item to the selected player inventory slot.
            Player.inventory[inventorySlot] = currentGearItem;
            // Report that the gear transfer succeeded.
            return true;
        }

        // Check whether an item is valid for one of the Warrior's twelve gear slots.
        public bool CanPlaceItemInSlot(int slot, Item item)
        {
            // Allow empty items so players can remove their equipped gear.
            if (item.IsAir)
            {
                // Confirm that an empty item can be placed in any unlocked slot.
                return true;
            }

            // Accept accessories only in one of the seven accessory slots.
            if (slot >= AccessorySlot1 && slot <= AccessorySlot7)
            {
                // Report whether this item is a functional accessory.
                return item.accessory;
            }

            // Validate armor types, ranged weapons, and ammunition by slot category.
            switch (slot)
            {
                // Accept head armor items in the head slot.
                case HeadSlot:
                    // Report whether this item has a head equipment slot.
                    return item.headSlot >= 0;
                // Accept body armor items in the body slot.
                case BodySlot:
                    // Report whether this item has a body equipment slot.
                    return item.bodySlot >= 0;
                // Accept leg armor items in the leg slot.
                case LegsSlot:
                    // Report whether this item has a leg equipment slot.
                    return item.legSlot >= 0;
                // Accept ranged damage items as the Warrior's weapon.
                case WeaponSlot:
                    // Require ranged damage and either a standard projectile or custom Warrior support.
                    return item.DamageType.CountsAsClass(DamageClass.Ranged) && (item.damage > 0 || item.ModItem is IWarriorWeapon) && (item.shoot > ProjectileID.None || item.ModItem is IWarriorWeapon);
                // Accept ammunition only when it matches the current weapon's ammo type.
                case AmmoSlot:
                    // Check whether the item is ammo for the equipped ranged weapon.
                    return item.ammo != 0 && (GearItems[WeaponSlot].IsAir || GearItems[WeaponSlot].useAmmo == item.ammo);
                // Reject values that do not identify a Warrior gear slot.
                default:
                    // Report that the unknown slot cannot accept an item.
                    return false;
            }
        }

        // Initialize each gear slot with an empty Terraria item.
        public override void Initialize()
        {
            // Prepare each equipment slot before it is displayed or saved.
            for (int slot = 0; slot < GearSlotCount; slot++)
            {
                // Create an empty item for this gear slot.
                GearItems[slot] = new Item();
            }
        }

        // Save permanent unlocks and modded gear with the player's character.
        public override void SaveData(TagCompound tag)
        {
            // Store each slot's unlocked state and item data.
            for (int slot = 0; slot < GearSlotCount; slot++)
            {
                // Save whether this gear slot has been permanently purchased.
                tag[$"WarriorSlotUnlocked{slot}"] = UnlockedSlots[slot];
                // Save the item, including its modded data, in this gear slot.
                tag[$"WarriorGearItem{slot}"] = ItemIO.Save(GearItems[slot]);
            }
        }

        // Restore unlocked slots and their items when the player's character loads.
        public override void LoadData(TagCompound tag)
        {
            // Restore each slot's unlock state and saved item.
            for (int slot = 0; slot < GearSlotCount; slot++)
            {
                // Restore this slot's purchase state when the save contains it.
                UnlockedSlots[slot] = tag.ContainsKey($"WarriorSlotUnlocked{slot}") && tag.GetBool($"WarriorSlotUnlocked{slot}");
                // Restore the serialized item or use an empty item for older saves.
                GearItems[slot] = tag.ContainsKey($"WarriorGearItem{slot}") ? ItemIO.Load(tag.GetCompound($"WarriorGearItem{slot}")) : new Item();
            }
        }

        // Send the saved Warrior gear when the server synchronizes this player.
        public override void SyncPlayer(int toWho, int fromWho, bool newPlayer)
        {
            // Send player loadout data only from the multiplayer server.
            if (Main.netMode == NetmodeID.Server)
            {
                // Send this player's gear to the client receiving player synchronization.
                ModContent.GetInstance<global::firstMod.firstMod>().SendWarriorLoadout(Player, toWho);
            }
        }

    }
}
