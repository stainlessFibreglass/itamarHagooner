using firstMod.Common.Base;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace firstMod.content.Projectiles
{
    public class SuperrangProjectile : BaseBoomerangProjectile
    {

        private HashSet<int> hitOnReturn = new HashSet<int>();


        public override bool PreAI()
        {
            if (Projectile.localAI[0] == 0f)
            {
                Projectile.localAI[0] = 1f;
                Projectile.velocity *= 1.3f;

                Projectile.localAI[1] = Projectile.velocity.Length();
            }

            return true;
        }


        public override void PostAI()
        {
            Player owner = Main.player[Projectile.owner];
            Vector2 toOwner = owner.Center - Projectile.Center;
            bool isReturning = Vector2.Dot(Projectile.velocity, toOwner) > 0f;

            if (isReturning)
            {
                float desiredSpeed = Projectile.localAI[1];
                if (desiredSpeed <= 0f)
                    desiredSpeed = Projectile.velocity.Length();

                if (toOwner.LengthSquared() > 0.0001f)
                    Projectile.velocity = Vector2.Normalize(toOwner) * desiredSpeed;
            }
        }

        public override void SetDefaults()
        {

            SetBoomerangDefaults(vanillaAIType: ProjectileID.WoodenBoomerang, width: 30, height: 30, scale: 0.8f, penetrate: 1);
        }

        public override string Texture => "FirstMod/content/Items/Weapons/Meele/Superrang/Superrang";

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            SoundEngine.PlaySound(SoundID.NPCHit2, target.Center); 

            for (int i = 0; i < 50; i++)
                Dust.NewDust(target.position, target.width, target.height, DustID.Tungsten, 1f, 1f, 200, default, 1.6f);
            for (int i = 0; i < 25; i++)
            {
                int fireDust = Dust.NewDust(target.position, 30, 30, DustID.Tungsten, 0f, 0f, 100, default, 1.4f);
                Main.dust[fireDust].noGravity = true;
            }

            Player owner = Main.player[Projectile.owner];
            Vector2 toOwner = owner.Center - Projectile.Center;
            bool isReturning = Vector2.Dot(Projectile.velocity, toOwner) > 0f; 
            Projectile.velocity *= 1.3f;

            if (Projectile.owner != Main.myPlayer)
                return;

            if (isReturning)
            {

                Projectile.penetrate = -1;

                hitOnReturn.Add(target.whoAmI);
                return; 
            }

            Projectile.Kill();
        }

        public override bool? CanHitNPC(NPC target)
        {

            Player owner = Main.player[Projectile.owner];
            Vector2 toOwner = owner.Center - Projectile.Center;
            bool isReturning = Vector2.Dot(Projectile.velocity, toOwner) > 0f;

            if (isReturning && hitOnReturn.Contains(target.whoAmI))
                return false;

            return null;    
        }
    }
}