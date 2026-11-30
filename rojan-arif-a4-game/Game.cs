// Include the namespaces (code libraries) you need below.
using System;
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
        
        Slime[] slimes = new Slime[8];
        Link link = new Link();

        //Hitbox stuff
        bool isLinkdead;

        public void Setup()
        {
            Window.SetTitle("Link the Slime Killer");
            Window.SetSize(1600, 900);

            for (int i = 0; i < slimes.Length; i += 1)
            {
                slimes[i] = new Slime();
                slimes[i].Setup();
            }

            link.Setup(0, KeyboardKey.Left, KeyboardKey.Right, KeyboardKey.A, KeyboardKey.D);
            isLinkdead = false;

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
                slimes[i].Update();


            }

            link.Update();

           // if (isLinkdead)
            //{
                //Draw.(string "You Lose", 800, 600);
            //}
            



            
        }
    }

}
