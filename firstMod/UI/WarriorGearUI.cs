// Import delegates for sending UI actions to the multiplayer handler.
using System;
// Import collections for registering the interface layer.
using System.Collections.Generic;
// Import vectors and frame timing for interface placement and updates.
using Microsoft.Xna.Framework;
// Import sprite drawing for item slots and labels.
using Microsoft.Xna.Framework.Graphics;
// Import Terraria game state and item-slot drawing.
using Terraria;
// Import player gear data for the interface.
using firstMod.content.Players;
// Import mod content lookup and ModSystem integration.
using Terraria.ModLoader;
// Import standard interface elements and event handling.
using Terraria.GameContent.UI.Elements;
// Import the tModLoader user-interface framework.
using Terraria.UI;

// Host the Warrior equipment panel and its interaction elements.
namespace firstMod.UI
{
    // Update and draw the Warrior gear panel above the game world.
    public class WarriorGearUISystem : ModSystem
    {
        // Store the active custom interface controller.
        private UserInterface _interface;
        // Store the Warrior gear panel state.
        private WarriorGearUI _state;
        // Allow the mod packet handler to receive slot-purchase requests.
        public static Action<int> PurchaseRequested;
        // Allow the mod packet handler to receive gear-transfer requests.
        public static Action<int, int> TransferRequested;

        // Create the interface on clients but skip it on dedicated servers.
        public override void Load()
        {
            // Avoid loading graphical UI objects on a dedicated server.
            if (Main.dedServ)
            {
                // Stop initialization when no game graphics are available.
                return;
            }

            // Create the Warrior gear panel state.
            _state = new WarriorGearUI();
            // Create the interface controller for the panel.
            _interface = new UserInterface();
            // Set the panel as the current interface state.
            _interface.SetState(_state);
        }

        // Update the custom panel only while it is open.
        public override void UpdateUI(GameTime gameTime)
        {
            // Run UI updates while the Warrior gear panel is visible.
            if (_state != null && _state.Visible)
            {
                // Mark pointer interaction as UI input while the panel is active.
                Main.LocalPlayer.mouseInterface = true;
                // Update the active interface elements.
                _interface.Update(gameTime);
            }
        }

        // Draw the Warrior panel above the normal game interface.
        public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
        {
            // Find the interface layer above which the gear panel should be drawn.
            int mouseTextIndex = layers.FindIndex(layer => layer.Name.Equals("Vanilla: Mouse Text"));
            // Add the panel when Terraria's mouse-text layer is present.
            if (mouseTextIndex != -1)
            {
                // Insert the gear panel before mouse text so item tooltips remain visible.
                layers.Insert(mouseTextIndex, new LegacyGameInterfaceLayer("firstMod:WarriorGear", DrawInterface, InterfaceScaleType.UI));
            }
        }

        // Draw the panel only when the interface has been opened.
        private bool DrawInterface()
        {
            // Draw the interface when the panel and controller are initialized and visible.
            if (_interface != null && _state != null && _state.Visible)
            {
                // Render the Warrior gear panel using Terraria's UI scale.
                _interface.Draw(Main.spriteBatch, Main.gameTimeCache);
            }

            // Keep the remaining interface layers available to Terraria.
            return true;
        }

        // Open the gear panel and clear any previously selected gear slot.
        public void OpenPanel()
        {
            // Open the panel only when this client has graphical interface objects.
            if (_state != null && _interface != null)
            {
                // Show the gear panel.
                _state.Visible = true;
                // Clear any pending gear-slot selection.
                WarriorGearUI.SelectedGearSlot = -1;
                // Make the gear panel the active user interface.
                _interface.SetState(_state);
            }
        }

        // Close the gear panel and clear any pending gear-slot selection.
        public void ClosePanel()
        {
            // Hide the panel when its state exists.
            if (_state != null)
            {
                // Stop rendering the gear panel.
                _state.Visible = false;
                // Clear any selected gear slot.
                WarriorGearUI.SelectedGearSlot = -1;
                // Remove the active custom interface state.
                _interface.SetState(null);
            }
        }

        // Release interface references when the mod unloads.
        public override void Unload()
        {
            // Remove event handlers when tModLoader unloads the mod.
            PurchaseRequested = null;
            // Remove gear-transfer handlers when tModLoader unloads the mod.
            TransferRequested = null;
            // Release the interface controller.
            _interface = null;
            // Release the panel state.
            _state = null;
        }
    }

    // Display permanent slot purchases, equipped gear, and the player's inventory.
    public class WarriorGearUI : UIState
    {
        // Store the panel's visibility for the interface system.
        public bool Visible { get; set; }
        // Store the selected gear slot waiting for an inventory item swap.
        public static int SelectedGearSlot { get; set; } = -1;

        // Build the UI panel, gear slots, and player-inventory slots.
        public override void OnInitialize()
        {
            // Create the main gear panel background.
            UIPanel panel = new UIPanel();
            // Set the panel's width in UI pixels.
            panel.Width.Set(640f, 0f);
            // Set the panel's height to fit two gear rows and five inventory rows.
            panel.Height.Set(570f, 0f);
            // Center the panel horizontally.
            panel.HAlign = 0.5f;
            // Center the panel vertically.
            panel.VAlign = 0.5f;
            // Add the main panel to the UI state.
            Append(panel);

            // Create a short title for the gear panel.
            UIText title = new UIText("Gear");
            // Position the title near the top of the panel.
            title.Left.Set(20f, 0f);
            // Set the title's vertical position.
            title.Top.Set(12f, 0f);
            // Add the title to the panel.
            panel.Append(title);

            // Create short instructions for selecting gear and inventory items.
            UIText instructions = new UIText("Pick gear, then item.");
            // Position the instructions below the title.
            instructions.Left.Set(20f, 0f);
            // Set the instruction text's vertical position.
            instructions.Top.Set(42f, 0f);
            // Add the instructions to the panel.
            panel.Append(instructions);

            // Create a short close button for the panel.
            UITextPanel<string> closeButton = new UITextPanel<string>("X");
            // Set the close button's width.
            closeButton.Width.Set(70f, 0f);
            // Set the close button's height.
            closeButton.Height.Set(32f, 0f);
            // Align the button to the right side of the panel.
            closeButton.HAlign = 1f;
            // Position the button at the top of the panel.
            closeButton.Top.Set(8f, 0f);
            // Close the gear panel when its button is clicked.
            closeButton.OnLeftClick += (evt, element) => ModContent.GetInstance<WarriorGearUISystem>().ClosePanel();
            // Add the close button to the panel.
            panel.Append(closeButton);

            // Add a labeled slot for each armor, weapon, ammo, and accessory category.
            for (int gearSlot = 0; gearSlot < WarriorLoadoutPlayer.GearSlotCount; gearSlot++)
            {
                // Calculate the slot's column in the six-column gear layout.
                int column = gearSlot % 6;
                // Calculate the slot's row in the two-row gear layout.
                int row = gearSlot / 6;
                // Create the label for the current gear category.
                UIText gearLabel = new UIText(GetGearLabel(gearSlot));
                // Position each category label above its item slot.
                gearLabel.Left.Set(24f + column * 98f, 0f);
                // Set the category label's vertical position in its gear row.
                gearLabel.Top.Set(78f + row * 92f, 0f);
                // Add the category label to the panel.
                panel.Append(gearLabel);

                // Create the clickable Warrior gear slot.
                WarriorGearSlotElement gearElement = new WarriorGearSlotElement(gearSlot);
                // Position the gear slot beneath its category label.
                gearElement.Left.Set(24f + column * 98f, 0f);
                // Set the gear slot's vertical position in its gear row.
                gearElement.Top.Set(102f + row * 92f, 0f);
                // Add the gear slot to the panel.
                panel.Append(gearElement);
            }

            // Add all fifty main inventory slots for secure gear transfers.
            for (int inventorySlot = 0; inventorySlot < 50; inventorySlot++)
            {
                // Create the clickable player-inventory slot.
                WarriorPlayerInventorySlotElement inventoryElement = new WarriorPlayerInventorySlotElement(inventorySlot);
                // Arrange the inventory slots in ten columns.
                inventoryElement.Left.Set(24f + inventorySlot % 10 * 54f, 0f);
                // Arrange the inventory slots in five rows beneath the gear slots.
                inventoryElement.Top.Set(266f + inventorySlot / 10 * 54f, 0f);
                // Add the inventory slot to the panel.
                panel.Append(inventoryElement);
            }
        }

        // Return a short name for each gear-slot category.
        public static string GetGearLabel(int gearSlot)
        {
            // Return the head armor label for the head slot.
            if (gearSlot == WarriorLoadoutPlayer.HeadSlot)
            {
                // Display the head armor category.
                return "Head";
            }

            // Return the body armor label for the body slot.
            if (gearSlot == WarriorLoadoutPlayer.BodySlot)
            {
                // Display the body armor category.
                return "Body";
            }

            // Return the leg armor label for the leg slot.
            if (gearSlot == WarriorLoadoutPlayer.LegsSlot)
            {
                // Display the leg armor category.
                return "Legs";
            }

            // Return the weapon label for the ranged weapon slot.
            if (gearSlot == WarriorLoadoutPlayer.WeaponSlot)
            {
                // Display the weapon category.
                return "Weapon";
            }

            // Return the ammunition label for the ammo slot.
            if (gearSlot == WarriorLoadoutPlayer.AmmoSlot)
            {
                // Display the ammunition category.
                return "Ammo";
            }

            // Return a short numbered label for each accessory slot.
            return $"A{gearSlot - WarriorLoadoutPlayer.AccessorySlot1 + 1}";
        }

        // Return a short platinum price for one locked gear slot.
        public static string GetPurchaseLabel(int gearSlot)
        {
            // Return the ranged weapon slot's 30-platinum price.
            if (gearSlot == WarriorLoadoutPlayer.WeaponSlot)
            {
                // Display the short weapon price.
                return "30p";
            }

            // Return the first accessory slot's 1-platinum price.
            if (gearSlot == WarriorLoadoutPlayer.AccessorySlot1)
            {
                // Display the short first accessory price.
                return "1p";
            }

            // Return the second accessory slot's 3-platinum price.
            if (gearSlot == WarriorLoadoutPlayer.AccessorySlot2)
            {
                // Display the short second accessory price.
                return "3p";
            }

            // Return the third accessory slot's 5-platinum price.
            if (gearSlot == WarriorLoadoutPlayer.AccessorySlot3)
            {
                // Display the short third accessory price.
                return "5p";
            }

            // Return the fourth accessory slot's 10-platinum price.
            if (gearSlot == WarriorLoadoutPlayer.AccessorySlot4)
            {
                // Display the short fourth accessory price.
                return "10p";
            }

            // Return the fifth accessory slot's 30-platinum price.
            if (gearSlot == WarriorLoadoutPlayer.AccessorySlot5)
            {
                // Display the short fifth accessory price.
                return "30p";
            }

            // Return the sixth accessory slot's 50-platinum price.
            if (gearSlot == WarriorLoadoutPlayer.AccessorySlot6)
            {
                // Display the short sixth accessory price.
                return "50p";
            }

            // Return the seventh accessory slot's 100-platinum price.
            if (gearSlot == WarriorLoadoutPlayer.AccessorySlot7)
            {
                // Display the short seventh accessory price.
                return "100p";
            }

            // Display the 10-platinum price for armor and ammo slots.
            return "10p";
        }
    }

    // Draw and select one purchasable Warrior gear slot.
    public class WarriorGearSlotElement : UIElement
    {
        // Store the equipment category represented by this element.
        private readonly int _gearSlot;

        // Associate this UI element with its Warrior gear slot index.
        public WarriorGearSlotElement(int gearSlot)
        {
            // Remember which gear slot this element displays.
            _gearSlot = gearSlot;
            // Set the item slot's width.
            Width.Set(52f, 0f);
            // Set the item slot's height.
            Height.Set(52f, 0f);
        }

        // Draw the gear item and the price for a locked slot.
        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            // Read the local player's saved Warrior gear.
            WarriorLoadoutPlayer loadout = Main.LocalPlayer.GetModPlayer<WarriorLoadoutPlayer>();
            // Get the current UI element's screen position.
            CalculatedStyle dimensions = GetDimensions();
            // Draw the item assigned to this gear slot.
            ItemSlot.Draw(spriteBatch, loadout.GearItems, ItemSlot.Context.InventoryItem, _gearSlot, new Vector2(dimensions.X, dimensions.Y));

            // Draw the permanent purchase cost while this slot is locked.
            if (!loadout.IsSlotUnlocked(_gearSlot))
            {
                // Display the weapon's price above its locked slot.
                // Read the short purchase price for this slot category.
                string price = WarriorGearUI.GetPurchaseLabel(_gearSlot);
                // Draw the purchase price over the locked slot.
                Utils.DrawBorderString(spriteBatch, price, new Vector2(dimensions.X - 4f, dimensions.Y + 34f), Color.White, 0.65f);
            }

            // Mark the selected gear slot so the player knows which item will be swapped.
            if (WarriorGearUI.SelectedGearSlot == _gearSlot)
            {
                // Draw the short selected-state label beneath the item slot.
                Utils.DrawBorderString(spriteBatch, "Sel.", new Vector2(dimensions.X - 4f, dimensions.Y + 54f), Color.Yellow, 0.65f);
            }
        }

        // Buy this slot or select it for an inventory-item swap.
        public override void LeftClick(UIMouseEvent evt)
        {
            // Read the local player's saved Warrior gear.
            WarriorLoadoutPlayer loadout = Main.LocalPlayer.GetModPlayer<WarriorLoadoutPlayer>();
            // Mark the pointer as interacting with the gear interface.
            Main.LocalPlayer.mouseInterface = true;

            // Request a permanent purchase when this gear slot is locked.
            if (!loadout.IsSlotUnlocked(_gearSlot))
            {
                // Send the slot purchase request to the server handler.
                WarriorGearUISystem.PurchaseRequested?.Invoke(_gearSlot);
                // Stop before selecting a locked gear slot.
                return;
            }

            // Select this unlocked gear slot for the next inventory click.
            WarriorGearUI.SelectedGearSlot = _gearSlot;
        }
    }

    // Draw and select one item in the player's main inventory.
    public class WarriorPlayerInventorySlotElement : UIElement
    {
        // Store the player's inventory index represented by this element.
        private readonly int _inventorySlot;

        // Associate this UI element with one of the player's inventory indexes.
        public WarriorPlayerInventorySlotElement(int inventorySlot)
        {
            // Remember which player inventory slot this element displays.
            _inventorySlot = inventorySlot;
            // Set the inventory slot's width.
            Width.Set(52f, 0f);
            // Set the inventory slot's height.
            Height.Set(52f, 0f);
        }

        // Draw the player's item in this custom inventory slot.
        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            // Draw this item from the local player's main inventory.
            ItemSlot.Draw(spriteBatch, Main.LocalPlayer.inventory, ItemSlot.Context.InventoryItem, _inventorySlot, new Vector2(GetDimensions().X, GetDimensions().Y));
        }

        // Request a server-validated swap with the selected Warrior gear slot.
        public override void LeftClick(UIMouseEvent evt)
        {
            // Mark the pointer as interacting with the gear interface.
            Main.LocalPlayer.mouseInterface = true;
            // Stop if the player has not selected an unlocked Warrior gear slot.
            if (WarriorGearUI.SelectedGearSlot < 0)
            {
                // Leave the player inventory unchanged until a gear slot is selected.
                return;
            }

            // Request the selected player's inventory item be swapped into Warrior gear.
            WarriorGearUISystem.TransferRequested?.Invoke(WarriorGearUI.SelectedGearSlot, _inventorySlot);
            // Clear the selected gear slot after sending the transfer request.
            WarriorGearUI.SelectedGearSlot = -1;
        }
    }
}
