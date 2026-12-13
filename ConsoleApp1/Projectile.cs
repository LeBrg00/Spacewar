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
    public void check(Rectangle r, Rectangle l)
    {
        Move();
        draw();
        TouchEdge();
        overlap(r,l);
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
    private int overlap(Rectangle right, Rectangle left)
    {
        if (Raylib.CheckCollisionPointRec(position, right))
        {
            return 1;
        }
        if(Raylib.CheckCollisionPointRec(position, left))
        {
            return 2;
        }
        else return 0;
    }
}
