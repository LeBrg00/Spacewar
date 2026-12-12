using System.Numerics;
class Object
{
    protected new Vector2 position;
    protected new Vector2 velocity;
    protected void Move()
    {
        position=position+velocity;
    }
    protected void TouchEdge()
    {
        if (position.X <= -50)
        {
            position.X=840;
        }
        if (position.X >= 900)
        {
            position.X=-49;
        }
        if (position.Y <= -50)
        {
            position.Y=630;
        }
        if (position.Y >= 650)
        {
            position.Y=-20;
        }
    }
}