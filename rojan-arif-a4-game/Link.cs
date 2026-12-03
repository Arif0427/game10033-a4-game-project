using System;
using System.Numerics;

namespace MohawkGame2D;

public class Link
{
    Texture2D spritesheet = Graphics.LoadTexture("../../../../assets/graphics/link.png");
    public Vector2 position;
    int currentFrame;
    public int[] currentAnimation;
    int characterRow;
    float speed;
    float timeElapsedSinceLastFrame;
    public float hitboxRadius;
    public float hurtboxRadius;
    public Vector2 hitboxPosL;
    public Vector2 hitboxPosR;
    public Vector2 hurtboxPos;

    // Character inputs
    KeyboardKey moveLeft;
    KeyboardKey moveRight;
    KeyboardKey atkLeft;
    KeyboardKey atkRight;

    // Frame counts
    public int[] walkLeft = [10, 11, 12, 13, 14, 15];
    public int[] walkRight = [1, 2, 3, 4, 5, 6];
    public int[] attackLeft = [16, 17];
    public int[] attackRight = [7, 8];

    // Size
    const int width = 128;
    const int height = 128;
    const float secondsPerFrame = 0.100f;

    public void Setup(int spritesheetRow, KeyboardKey mL, KeyboardKey mR, KeyboardKey aL, KeyboardKey aR)
    {
        // Initialize which animation to use
        currentAnimation = walkLeft;
        characterRow = spritesheetRow;

        // Set up initial variables
        speed = 16 * 4 * 4;
        hitboxRadius = 50;
        hitboxPosL = new Vector2(50, 220); //position hitbox in relation to scaled graphic
        hitboxPosR = new Vector2(462, 220); //position hitbox in relation to scaled graphic
        hurtboxRadius = 35;
        hurtboxPos = new Vector2(256, 200);

        // Start position
        position = new Vector2(1300, 250);

        // Set character inputs
        moveLeft = mL;
        moveRight = mR;
        atkLeft = aL;
        atkRight = aR;

    }

    public void Update()
    {
        // Update time used to play animation
        timeElapsedSinceLastFrame += Time.DeltaTime;
        // used to know if we update animation frame
        bool hasMoved = false;
        bool hasAttacked = false;

        // Move Left
        if (Input.IsKeyboardKeyDown(moveLeft) )
        {
            currentAnimation = walkLeft;
            position.X -= speed * Time.DeltaTime;
            hasMoved = true;
        }

        // Move Right
        else if (Input.IsKeyboardKeyDown(moveRight) )
        {
            currentAnimation = walkRight;
            position.X += speed * Time.DeltaTime;
            hasMoved = true;
        }
        
        // Attack Left
        if (Input.IsKeyboardKeyDown(atkLeft))
        {
            currentAnimation = attackLeft;
            position.X += 0 * Time.DeltaTime;
            hasAttacked = true;
        }


        // Attack Right
        else if (Input.IsKeyboardKeyDown(atkRight))
        {
            currentAnimation = attackRight;
            position.X += 0 * Time.DeltaTime;
            hasAttacked = true;
        }

        // If moving, run the animation
        if (hasMoved == true & hasAttacked == false)
        {
            if (timeElapsedSinceLastFrame >= secondsPerFrame)
            {
                // Move frame index forward and wrap it around
                currentFrame += 1;
                currentFrame %= currentAnimation.Length;
                // Reset time since last update
                timeElapsedSinceLastFrame = 0;
            }
        }
        // If attacking, run the animation
        else if (hasMoved == false & hasAttacked == true)
        {
            if (timeElapsedSinceLastFrame >= secondsPerFrame)
            {
                // Move frame index forward and wrap it around
                currentFrame += 1;
                currentFrame %= currentAnimation.Length;
                // Reset time since last update
                timeElapsedSinceLastFrame = 0;
            }
        }

        else if (hasMoved == true & hasAttacked == true)
        {
            currentFrame = 1; //gives slideing animationS
        }
        
        else // hasMoved == false
        {
            // Reset to resting frame for animation
           
            currentFrame = 0;
        }

        //
        currentFrame %= currentAnimation.Length;

        // Select which frames to use from the spritesheet
        int spriteFrame = currentAnimation[currentFrame];
        int subsetX = spriteFrame * width;
        int subsetY = characterRow * height;
        Vector2 subsetOrigin = new Vector2(subsetX, subsetY);
        Vector2 subsetSize = new Vector2(width, height);

        Graphics.Scale = 4;
        Graphics.DrawSubset(spritesheet, position, subsetOrigin, subsetSize);

        

        ////Hitboxes
        //Draw.SetLineColor(255, 0, 0, 125);
        //Draw.SetFillColor(255, 0, 0, 70);
        
        //if (Input.IsKeyboardKeyDown(atkLeft))
        //{
        //    Draw.Circle(position + hitboxPosL, hitboxRadius);
        //}

        //else if (Input.IsKeyboardKeyDown(atkRight))
        //{
        //    Draw.Circle(position + hitboxPosR, hitboxRadius);
        //}


        ////Hurtbox
        //Draw.SetLineColor(0, 255, 0, 125);
        //Draw.SetFillColor(0, 255, 0, 70);
        //Draw.Circle(position + hurtboxPos, hurtboxRadius);

    }

}
