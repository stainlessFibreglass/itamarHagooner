using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.ModLoader;
using Terraria;

namespace firstMod.content.Dusts
{
    public class GlowSmoke : ModDust
    {
        public override string Texture => "firstMod/content/Items/Weapons/Magic/NoNameStaff/NoNameStaffSpore";
        public override void OnSpawn(Dust dust)
        {
            dust.noGravity = true;
            dust.frame = new Rectangle(0, Main.rand.Next(3), 32, 32);
            dust.rotation = Main.rand.NextFloat(6.28f);
        }

        public override bool Update(Dust dust)
        {
            dust.velocity *= 0.95f;
            dust.velocity.X *= 0.98f;
            dust.velocity.Y -= 0.035f;

            dust.position += dust.velocity;

            dust.alpha += 3;
            dust.scale *= 1.015f;

            if (dust.alpha >= 255)
                dust.active = false;

            Lighting.AddLight(dust.position, dust.color.ToVector3() * 0.15f);

            if (dust.alpha >= 255)
                dust.active = false;

            return false;
        }

        public override bool PreDraw(Dust dust)
        {
            Color color = dust.color;

            Texture2D tex = ModContent.Request<Texture2D>(Texture).Value;
            Texture2D bloom = ModContent.Request<Texture2D>("firstmod/Assets/GlowVerySoft").Value;

            Rectangle frame = tex.Frame(1, 3, 0, dust.frame.Y);

            float progress = 1f - dust.alpha / 255f;

            float fadeIn;
            if (progress < 0.25f)
                fadeIn = progress / 0.25f;
            else
                fadeIn = 1f - (progress - 0.25f) / 0.75f;

            Main.spriteBatch.Draw(tex, dust.position - Main.screenPosition, frame, color * 0.5f * fadeIn, dust.rotation, frame.Size() / 2f, dust.scale * MathHelper.Lerp(1f, 1.5f, progress), SpriteEffects.None, 0f);

            Main.spriteBatch.Draw(bloom, dust.position - Main.screenPosition, null, color with { A = 0 } * 0.25f * fadeIn, dust.rotation, bloom.Size() / 2f, dust.scale * MathHelper.Lerp(1f, 1.5f, progress), SpriteEffects.None, 0f);

            return false;
        }
    }
}