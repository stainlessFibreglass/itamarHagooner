using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.GameContent.ItemDropRules;
using firstMod.content.Items.Weapons.Magic.MagicGuitar;

namespace firstMod.content.Players.GlobalNPCs
{
    public class FirstModGlobalNPC : GlobalNPC
    {
        public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
        {
            // ose she ze ipol mehacultist
            if (npc.type == NPCID.CultistBoss)
            {

                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<MagicGuitar>(), 4));
            }
        }
    }
}
