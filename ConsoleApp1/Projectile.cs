using System.Numerics;
using Raylib_cs;
class Projectile:Object
{
    private int timmer;
    public Projectile(Vector2 start,Vector2 speed)
    {
        position=start;
        velocity=speed;
    }
    public void check()
    {
        Move();
        draw();
        TouchEdge();
        timmer++;
    }
    private void draw()
    {
        Raylib.DrawCircleV(position,4,Color.White);
    }
    public bool destroy()
    {
        if (timmer > 240)
        {
            return true;
        }
        else return false;
    }
    public int overlap(Vector2 right, Vector2 left)
    {
        if (timmer>10)
        {
        if (Raylib.CheckCollisionPointCircle(position, right,20))
        {
            return 1;
        }
        if(Raylib.CheckCollisionPointCircle(position, left,20))
        {
            return 2;
        }
        }
        return 0;
    }
}
