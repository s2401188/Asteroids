
using System.Numerics;

public class GameObject
{
    public Vector2 Position;
    public Vector2 Velocity;

    public float Radius = 10;

    public virtual void Update(float deltaTime)
    {
        // Liikutetaan objektia
        Position += Velocity * deltaTime;

        // Ruudun reunat
        if (Position.X < 0)
            Position.X = 800;

        if (Position.X > 800)
            Position.X = 0;

        if (Position.Y < 0)
            Position.Y = 600;

        if (Position.Y > 600)
            Position.Y = 0;
    }
}
