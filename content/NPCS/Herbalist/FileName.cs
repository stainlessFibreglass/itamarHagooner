using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Localization;


namespace firstMod.content.NPCS.Herbalist
{

    public class Herbkeeper : ModNPC
    {

        public override string Texture => "firstMod/content/NPCS/Herbalist/WaterMelonWorrior";

        // Tell Terraria that this custom sprite contains a single animation frame.
        public override void SetStaticDefaults()
        {
            // Prevent the game from selecting animation rows that are not in the sprite.
            Main.npcFrameCount[Type] = 1;
        }

        // Configure the NPC as an available town resident.
        public override bool CanTownNPCSpawn(int numTownNPCs)
        {
            // Require Skeletron and either the Eater of Worlds or Brain of Cthulhu to be defeated.
            return NPC.downedBoss3 && NPC.downedBoss2;
        }

        // Set the NPC's core town, combat, and animation properties.
        public override void SetDefaults()
        {
            //friendly town NPC.
            NPC.townNPC = true;
            //friendly to players.
            NPC.friendly = true;
            //NPC's collision-box in pixels.
            NPC.width = 18;
            //NPC's collision-box in pixels.
            NPC.height = 40;
            NPC.damage = 10;
            NPC.defense = 15;
            NPC.lifeMax = 250;
            NPC.knockBackResist = 0.5f;
            NPC.aiStyle = 7;
        }


        public override string GetChat()
        {

            return Language.GetTextValue($"Mods.{Mod.Name}.NPCs.Herbkeeper.Chat.Line{Main.rand.Next(1, 4)}");
        }


        public override void SetChatButtons(ref string button, ref string button2)
        {
            button = Language.GetTextValue("LegacyInterface.28");
        }


        public override void OnChatButtonClicked(bool firstButton, ref string shopName)
        {
            if (firstButton)
            {
                shopName = "Shop";
            }
        }

        public override void AddShops()
        {
            var shop = new NPCShop(Type);
            shop.Add(new Item(ItemID.Daybloom) { shopCustomPrice = Item.buyPrice(silver: 20) });
            shop.Add(new Item(ItemID.Moonglow) { shopCustomPrice = Item.buyPrice(silver: 20) });
            shop.Add(new Item(ItemID.Blinkroot) { shopCustomPrice = Item.buyPrice(silver: 20) });
            shop.Add(new Item(ItemID.Deathweed) { shopCustomPrice = Item.buyPrice(silver: 30) });
            shop.Add(new Item(ItemID.Waterleaf) { shopCustomPrice = Item.buyPrice(silver: 25) });
            shop.Add(new Item(ItemID.Fireblossom) { shopCustomPrice = Item.buyPrice(silver: 30) });
            shop.Add(new Item(ItemID.Shiverthorn) { shopCustomPrice = Item.buyPrice(silver: 25) });
            shop.Register();
        }
    }
}
