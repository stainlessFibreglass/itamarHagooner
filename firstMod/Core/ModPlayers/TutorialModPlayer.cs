using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace firstMod.Core.ModPlayers
{
    public class TutorialModPlayer : ModPlayer
    {
        public int shakeTimer;


        public override void ModifyScreenPosition()
        {
            if (shakeTimer > 0)
            {
                shakeTimer--;
                Vector2 Shake = new Vector2(Main.rand.NextFloat(shakeTimer), Main.rand.NextFloat(shakeTimer));
                Main.screenPosition += Shake;
            }
        }



        public void AddShake(int amount, bool clamped = true)
        {
            if (clamped)
            {
                if (shakeTimer < amount)
                {
                    shakeTimer = amount;
                }
                else
                {
                    shakeTimer += amount;
                }
            }
        }
    }
}
