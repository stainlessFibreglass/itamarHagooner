// Import the player, NPC, and item types used by the accessory compatibility contract.
using Terraria;

// Provide a contract that other mods can implement for custom Warrior accessory effects.
namespace firstMod.content.NPCS.Worrior
{
    // Let a modded accessory apply its custom effects to the hired Warrior.
    public interface IWarriorAccessory
    {
        // Update the Warrior's accessory effects once per server or single-player AI tick.
        void UpdateWarriorAccessory(Player owner, NPC warrior, Item accessory);
    }
}
