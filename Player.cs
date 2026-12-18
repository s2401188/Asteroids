using Raylib_cs;
using System;
using System.Numerics;

public class Class1
{
	public Class1()
	{
	}
}

using Raylib_cs;
using System.Numerics;

public class Player : GameObject
{
    public float Rotation = -90;
    public float Acceleration = 300;
    public float MaxSpeed = 300;

    public Player()
    {
        Position = new Vector2(400, 300);
        Velocity = Vector2.Zero;
        Radius = 15;
    }

    public override void Update(float deltaTime)
    {
        // Kääntyminen
        if (Raylib.IsKeyDown(KeyboardKey.Left))
            Rotation -= 180 * deltaTime;

        if (Raylib.IsKeyDown(KeyboardKey.Right))
            Rotation += 180 * deltaTime;

        // Rakettimoottori
        if (Raylib.IsKeyDown(KeyboardKey.Up))
        {
            float radians = Rotation * MathF.PI / 180;

            Vector2 direction = new Vector2(
                MathF.Cos(radians),
                MathF.Sin(radians)
            );

            Velocity += direction * Acceleration * deltaTime;
        }

        // Maksiminopeus
        if (Velocity.Length() > MaxSpeed)
        {
            Velocity = Vector2.Normalize(Velocity) * MaxSpeed;
        }

        // Perusliikkuminen ja reunat
        base.Update(deltaTime);
    }

    public void Draw()
    {
        float radians = Rotation * MathF.PI / 180;

        Vector2 direction = new Vector2(
            MathF.Cos(radians),
            MathF.Sin(radians)
        );

        Vector2 right = new Vector2(
            -direction.Y,
            direction.X
        );

        Vector2 tip = Position + direction * 20;
        Vector2 left = Position - direction * 15 + right * 12;
        Vector2 rightPoint = Position - direction * 15 - right * 12;

        Raylib.DrawTriangle(tip, left, rightPoint, Color.White);
    }
}
