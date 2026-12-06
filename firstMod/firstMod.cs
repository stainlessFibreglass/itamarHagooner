using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
// Import binary readers for custom multiplayer packets.
using System.IO;
// Import player and game state used by Warrior gear requests.
using Terraria;
// Import network message and multiplayer-mode identifiers.
using Terraria.ID;
// Import mod content lookup and packet handling.
using Terraria.ModLoader;
// Import saved Warrior loadout data.
using firstMod.content.Players;
// Import custom gear UI event handlers.
using firstMod.UI;
// Import item serialization for multiplayer loadout updates.
using Terraria.ModLoader.IO;

namespace firstMod
{
	// Please read https://github.com/tModLoader/tModLoader/wiki/Basic-tModLoader-Modding-Guide#mod-skeleton-contents for more information about the various files in a mod.
	public class firstMod : Mod
	{
		// Identify packets that purchase a Warrior equipment slot.
		private enum WarriorPacket : byte
		{
			// Request a permanent gear-slot purchase.
			PurchaseSlot,
			// Request a secure swap between a gear slot and player inventory.
			TransferItem,
			// Synchronize a player's Warrior loadout to clients.
			LoadoutSync
		}

		// Connect gear UI actions to the multiplayer request methods.
		public override void Load()
		{
			// Send permanent slot purchases through the server-authoritative handler.
			WarriorGearUISystem.PurchaseRequested = RequestWarriorSlotPurchase;
			// Send gear swaps through the server-authoritative handler.
			WarriorGearUISystem.TransferRequested = RequestWarriorGearTransfer;
		}

		// Handle purchase, transfer, and loadout synchronization packets.
		public override void HandlePacket(BinaryReader reader, int whoAmI)
		{
			// Read the packet's operation identifier.
			WarriorPacket packetType = (WarriorPacket)reader.ReadByte();
			// Route the packet to its operation-specific handler.
			switch (packetType)
			{
				// Handle a permanent gear-slot purchase request from a client.
				case WarriorPacket.PurchaseSlot:
					// Validate the client and purchase request on the server.
					HandlePurchaseRequest(reader, whoAmI);
					// Finish handling the purchase packet.
					break;
				// Handle a gear-to-inventory transfer request from a client.
				case WarriorPacket.TransferItem:
					// Validate the client and item transfer on the server.
					HandleTransferRequest(reader, whoAmI);
					// Finish handling the transfer packet.
					break;
				// Apply an authoritative gear loadout sent by the server.
				case WarriorPacket.LoadoutSync:
					// Receive the server's loadout update on a multiplayer client.
					ReceiveWarriorLoadout(reader);
					// Finish handling the synchronization packet.
					break;
			}
		}

		// Send a slot-purchase request to the server or process it locally.
		public static void RequestWarriorSlotPurchase(int slot)
		{
			// Get the local player who requested the gear slot.
			Player player = Main.LocalPlayer;
			// Process purchases directly in single-player.
			if (Main.netMode == NetmodeID.SinglePlayer)
			{
				// Attempt the purchase using the saved player loadout.
				player.GetModPlayer<WarriorLoadoutPlayer>().TryPurchaseSlot(slot);
				// Finish the local purchase request.
				return;
			}

			// Send purchase requests from a multiplayer client to the server.
			if (Main.netMode == NetmodeID.MultiplayerClient)
			{
				// Create a packet for the requested slot purchase.
				ModPacket packet = ModContent.GetInstance<global::firstMod.firstMod>().GetPacket();
				// Identify the packet as a Warrior slot purchase.
				packet.Write((byte)WarriorPacket.PurchaseSlot);
				// Include the requested gear slot index.
				packet.Write((byte)slot);
				// Send the purchase request to the server.
				packet.Send();
			}
		}

		// Send a gear-transfer request to the server or process it locally.
		public static void RequestWarriorGearTransfer(int gearSlot, int inventorySlot)
		{
			// Get the local player who requested the item transfer.
			Player player = Main.LocalPlayer;
			// Process item transfers directly in single-player.
			if (Main.netMode == NetmodeID.SinglePlayer)
			{
				// Swap the selected inventory item with the selected gear slot.
				player.GetModPlayer<WarriorLoadoutPlayer>().TrySwapGearWithInventory(gearSlot, inventorySlot);
				// Finish the local transfer request.
				return;
			}

			// Send item-transfer requests from a multiplayer client to the server.
			if (Main.netMode == NetmodeID.MultiplayerClient)
			{
				// Create a packet for the requested gear transfer.
				ModPacket packet = ModContent.GetInstance<global::firstMod.firstMod>().GetPacket();
				// Identify the packet as a Warrior item transfer.
				packet.Write((byte)WarriorPacket.TransferItem);
				// Include the selected gear-slot index.
				packet.Write((byte)gearSlot);
				// Include the player's inventory-slot index.
				packet.Write((byte)inventorySlot);
				// Send the transfer request to the server.
				packet.Send();
			}
		}

		// Verify the sender and charge the requested gear-slot price on the server.
		private void HandlePurchaseRequest(BinaryReader reader, int whoAmI)
		{
			// Read the requested gear slot index.
			int slot = reader.ReadByte();
			// Reject requests not received by a server from an active player.
			if (Main.netMode != NetmodeID.Server || whoAmI < 0 || whoAmI >= Main.maxPlayers || !Main.player[whoAmI].active)
			{
				// Ignore the invalid purchase request.
				return;
			}

			// Get the active player who sent the request.
			Player player = Main.player[whoAmI];
			// Purchase and unlock the slot only if the server accepts the payment.
			if (player.GetModPlayer<WarriorLoadoutPlayer>().TryPurchaseSlot(slot))
			{
				// Synchronize the player's updated coin inventory with all clients.
				SyncPlayerInventory(player);
				// Synchronize the newly purchased slot with all clients.
				SendWarriorLoadout(player);
			}
		}

		// Validate and perform an inventory-to-gear swap on the server.
		private void HandleTransferRequest(BinaryReader reader, int whoAmI)
		{
			// Read the gear-slot index selected by the player.
			int gearSlot = reader.ReadByte();
			// Read the player's inventory-slot index selected by the player.
			int inventorySlot = reader.ReadByte();
			// Reject requests not received by a server from an active player.
			if (Main.netMode != NetmodeID.Server || whoAmI < 0 || whoAmI >= Main.maxPlayers || !Main.player[whoAmI].active)
			{
				// Ignore the invalid item-transfer request.
				return;
			}

			// Get the active player who sent the request.
			Player player = Main.player[whoAmI];
			// Stop unless the server accepts the slot and item compatibility checks.
			if (!player.GetModPlayer<WarriorLoadoutPlayer>().TrySwapGearWithInventory(gearSlot, inventorySlot))
			{
				// Leave the player's inventory and Warrior gear unchanged.
				return;
			}

			// Synchronize the swapped inventory item with all clients.
			NetMessage.SendData(MessageID.SyncEquipment, -1, -1, null, player.whoAmI, inventorySlot);
			// Synchronize the updated Warrior gear with all clients.
			SendWarriorLoadout(player);
		}

		// Send a player's full Warrior loadout to a target client or all clients.
		public void SendWarriorLoadout(Player player, int toWho = -1)
		{
			// Create a packet containing this player's authoritative gear state.
			ModPacket packet = GetPacket();
			// Identify the packet as a Warrior loadout update.
			packet.Write((byte)WarriorPacket.LoadoutSync);
			// Identify which player's loadout is being synchronized.
			packet.Write((byte)player.whoAmI);
			// Read the player's saved loadout.
			WarriorLoadoutPlayer loadout = player.GetModPlayer<WarriorLoadoutPlayer>();
			// Serialize all slot unlocks and their gear items.
			for (int slot = 0; slot < WarriorLoadoutPlayer.GearSlotCount; slot++)
			{
				// Write the permanent unlock state for this gear slot.
				packet.Write(loadout.UnlockedSlots[slot]);
				// Write the complete item data, including other mods' item data.
				ItemIO.Send(loadout.GearItems[slot], packet);
			}

			// Send the loadout only to the requested client or broadcast it to all clients.
			packet.Send(toWho);
		}

		// Apply a server-authoritative loadout update on a multiplayer client.
		private static void ReceiveWarriorLoadout(BinaryReader reader)
		{
			// Ignore loadout updates that did not come from the server.
			if (Main.netMode != NetmodeID.MultiplayerClient)
			{
				// Reject client-originated or single-player loadout packets.
				return;
			}

			// Read the player index associated with this loadout.
			int playerIndex = reader.ReadByte();
			// Reject invalid player indexes before reading their gear state.
			if (playerIndex < 0 || playerIndex >= Main.maxPlayers)
			{
				// Ignore the malformed loadout packet.
				return;
			}

			// Get the player whose gear is being synchronized.
			WarriorLoadoutPlayer loadout = Main.player[playerIndex].GetModPlayer<WarriorLoadoutPlayer>();
			// Read each slot's unlock state and item data.
			for (int slot = 0; slot < WarriorLoadoutPlayer.GearSlotCount; slot++)
			{
				// Restore the server's permanent unlock state for this slot.
				loadout.UnlockedSlots[slot] = reader.ReadBoolean();
				// Restore the server's serialized gear item for this slot.
				loadout.GearItems[slot] = ItemIO.Receive(reader);
			}
		}

		// Synchronize all player inventory items after a slot purchase.
		private static void SyncPlayerInventory(Player player)
		{
			// Send every inventory slot because Terraria may take coins from multiple stacks.
			for (int slot = 0; slot < player.inventory.Length; slot++)
			{
				// Broadcast this inventory slot to all multiplayer clients.
				NetMessage.SendData(MessageID.SyncEquipment, -1, -1, null, player.whoAmI, slot);
			}
		}

	}
}
