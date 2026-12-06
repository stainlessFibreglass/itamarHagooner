// Import vector types for the projectile's firing direction.
using Microsoft.Xna.Framework;
// Import player, NPC, and item types used by the weapon compatibility contract.
using Terraria;
// Import projectile source information for custom weapon implementations.
using Terraria.DataStructures;

// Provide a contract that other mods can implement for custom Warrior weapon behavior.
namespace firstMod.content.NPCS.Worrior
{
    // Let a modded weapon replace the Warrior's default projectile firing behavior.
    public interface IWarriorWeapon
    {
        // Fire this weapon's custom effects for the Warrior on the server or in single-player.
        void ShootForWarrior(Player owner, NPC warrior, NPC target, Item weapon, Item ammo, IEntitySource source, Vector2 velocity, int damage, float knockback);
    }
}
