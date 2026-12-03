using System;
using System.Numerics;

namespace MohawkGame2D;

public class Slime
{
    Texture2D sprite = Graphics.LoadTexture("../../../../assets/graphics/slime.png");
    public Vector2 position;
    Vector2 velocity;
    public Vector2 hitboxPos; //in relation to the graphic origin position
    public float hitboxRadius;
    public int slimeHealth = 1;
    public bool slimeAlive;
    public void Setup()
    {
        position = Random.Vector2(1200, 450); //Max X to give Link a safe area to start, Max Y to ensure minimun slime jump height
        
    }

    public void Update()
    {
        hitboxRadius = 50;
        hitboxPos = new Vector2(64, 64); //position hitbox in relation to scaled graphic

        // GRAVITY
        // This pulls the slime to the ground to simulate jumping
        Vector2 gravity = new Vector2(0, 9.81f);
        velocity += gravity * Time.DeltaTime;
        position += velocity;

        // Contrain jumping to above the bridge
        bool isCollidingBottom = (position.Y) > 500;

        if (isCollidingBottom == true)
        {
            // Reposition to be touching bridge
            position.Y = 500;
            // Invert velocity on Y axis
            velocity.Y = -velocity.Y;
        }


        Graphics.Draw(sprite, position);

        ////Hitbox
        //Draw.SetLineColor(255, 0, 0, 125);
        //Draw.SetFillColor(255, 0, 0, 70);
        //Draw.Circle(position + hitboxPos, hitboxRadius);

    }

}
