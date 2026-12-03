// Include the namespaces (code libraries) you need below.
using System;
using System.Collections.Generic;
using System.Numerics;

// The namespace your code is in.
namespace MohawkGame2D
{
    /// <summary>
    ///     Your game code goes inside this class!
    /// </summary>
    public class Game
    {
        /// <summary>
        ///     Setup runs once before the game loop begins.
        /// </summary>
        Texture2D stage = Graphics.LoadTexture("../../../../assets/graphics/stage.png");
        Slime[] slimes = new Slime[100];
        Link link = new Link();
        int totalSlimes;
        int linkHealth;

        //Collision
        public bool Collision(Vector2 pos1, float radius1, Vector2 pos2, float radius2)
        {
            // Compute if circles overlap
            float radii = radius1 + radius2;
            bool isHit = Vector2.Distance(pos1, pos2) <= radii;
            // Return the results back to the calling point
            return isHit;
        }

        public void Setup()
        {
            Window.SetTitle("Link vs Slimes");
            Window.SetSize(1600, 900);

            for (int i = 0; i < slimes.Length; i += 1)
            {
                slimes[i] = new Slime();
                slimes[i].Setup();
                totalSlimes += 1;
            }

            link.Setup(0, KeyboardKey.Left, KeyboardKey.Right, KeyboardKey.A, KeyboardKey.D);
            linkHealth = 1;
        }

        /// <summary>
        ///     Update runs every frame.
        /// </summary>
        public void Update()
        {
            //Draw background stage
            Window.ClearBackground(200);
            Graphics.Scale = 0.5f;
            Graphics.Draw(stage, 0, 0);
            Graphics.Scale = 2;

            // Render Slimes
            for (int i = 0; i < slimes.Length; i++)
            {

                
                //Left attack
                if (Collision(link.position + link.hitboxPosL, link.hitboxRadius, slimes[i].position + slimes[i].hitboxPos, slimes[i].hitboxRadius) == true & link.attackLeft == link.currentAnimation)
                {
                    slimes[i].slimeHealth = 0;
                }

                //Right attack
                if (Collision(link.position + link.hitboxPosR, link.hitboxRadius, slimes[i].position + slimes[i].hitboxPos, slimes[i].hitboxRadius) == true & link.attackRight == link.currentAnimation)
                {
                    slimes[i].slimeHealth = 0;
                }

                if (slimes[i].slimeHealth == 1) 
                {
                    slimes[i].Update();
                    
                    //Delete Link if a living slime lands on his head
                    if (Collision(link.position + link.hurtboxPos, link.hurtboxRadius, slimes[i].position + slimes[i].hitboxPos, slimes[i].hitboxRadius) == true)
                    {
                        linkHealth = 0;
                    }
                }

            }

            if (linkHealth == 1)
            {
                link.Update();
            }

        }
    }

}
