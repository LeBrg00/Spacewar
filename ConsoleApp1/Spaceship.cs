using System.Numerics;
using System.Security.AccessControl;
using Raylib_cs;
class Spaceship:Object
{
    private new Vector2 barp;
    private Rectangle Hitbox;
    private int ammo;
    private int fuel;
    private float direction=0;
    private KeyboardKey shoot;
    private KeyboardKey thrust;
    private KeyboardKey rotateleft;
    private KeyboardKey rotateright;
    private Texture2D Spaceshiptexture;
    List<Projectile> projectiles=[];
    public Spaceship(KeyboardKey fire, KeyboardKey go, KeyboardKey rotleft, KeyboardKey rotright, Vector2 start, Vector2 barpos, Texture2D texture)//sets the controls start position, texture and position of health bars 
    {
        shoot=fire;
        thrust=go;
        rotateleft=rotleft;
        rotateright=rotright;
        position=start;
        fuel=200;
        ammo=20;
        barp=barpos;
        velocity=new(0,0);
        Spaceshiptexture=texture;
    }
    public Vector2 check(Vector2 right,Vector2 left)
    {
        Move();
        draw();
        accelarate();
        fire(right,left);
        Show(barp);
        rotate();
        TouchEdge();
        return position;
    }
    public void draw()//Draws the ship and its hitbox
    {
        Hitbox= new Rectangle((int)position.X,(int)position.Y,48,27);
        Rectangle source= new Rectangle(0,0,16,9);
        Vector2 origin = new ((float)Hitbox.Width/2, (float)Hitbox.Height/2 );
        Raylib.DrawTexturePro(Spaceshiptexture,source,Hitbox,origin,direction-90,Color.White);
    }
    private void accelarate()
    {
        if (Raylib.IsKeyDown(thrust))
        {
            if(fuel>0){
            fuel--;
            double radians1 = direction * (Math.PI / 180.0);
            double radians2 = direction * (Math.PI / 180.0);
            float sin=(float)Math.Sin(radians1);
            float cos=(float)Math.Cos(radians2);
            Vector2 velocityAdd = new (-sin/10,cos/10);
            velocity=velocity+velocityAdd;
            }
        }
    }
    private void fire(Vector2 right, Vector2 left)
    {
        if (Raylib.IsKeyPressed(shoot)&&ammo>0)
        {
            ammo--;
            double radians1 = direction * (Math.PI / 180.0);
            double radians2 = direction * (Math.PI / 180.0);
            float sin=(float)Math.Sin(radians1);
            float cos=(float)Math.Cos(radians2);
            Vector2 velocityAdd = new (-sin*5,cos*5);
            Vector2 pvel=velocity+velocityAdd;
            projectiles.Add(new Projectile(position,pvel));
        }
        for (int i = 0; i < projectiles.Count; i++)
        {
            projectiles[i].check();
            if (projectiles[i].destroy() == true)
            {
                projectiles.RemoveAt(i);
            }
        }
    }
    
    private void rotate()
    {
        if (Raylib.IsKeyDown(rotateleft))
        {
            direction= direction-2;
        }
        if (Raylib.IsKeyDown(rotateright))
        {
            direction=direction+2;
        }
    }
    public int overlap2(Vector2 r, Vector2 l)
    {
        for (int i = 0; i < projectiles.Count; i++)
        {
            return projectiles[i].overlap(r,l);
        }
        return 0;
    }
    private void Show(Vector2 barposition)
    {
        Bar(fuel,200,"Fuel",15, barposition,Color.White, Color.Orange);
        Bar(ammo,20,"Ammo",15, new Vector2(barposition.X,barposition.Y+20),Color.White, Color.LightGray);
    }
    private void Bar(int measurement,int maxMeasurement,string measurementName,int textsize, Vector2 position,Color boxColor, Color barColor) 
    {   //Draws a bar with a name and the value to the left. The bar has a set length multiplied by the measurement divided by the maxeasurement
        Raylib.DrawRectangleV(position,new Vector2(measurementName.Length*textsize/4*3,textsize+4),boxColor);
        Raylib.DrawText(measurementName,(int)position.X+4,(int)position.Y+2,textsize,Color.Black);
        string measurementLengt= measurement.ToString();
        Raylib.DrawRectangleV(new Vector2((int)position.X+measurementName.Length*textsize/4*3,(int)position.Y),new Vector2(measurementLengt.Length*textsize/4*3,textsize+4),boxColor);
        Raylib.DrawText(measurementLengt,4+(int)position.X+measurementName.Length*textsize/4*3,(int)position.Y+2,textsize,Color.Black);
        Raylib.DrawRectangleV(new Vector2((int)position.X+measurementName.Length*textsize/4*3+measurementLengt.Length*textsize/4*3,(int)position.Y),new Vector2(textsize*5,textsize+4),boxColor);
        float a=measurement;
        float b=maxMeasurement;
        float percentage=a/b;
        Raylib.DrawRectangleV(new Vector2((int)position.X+measurementName.Length*textsize/4*3+measurementLengt.Length*textsize/4*3,(int)position.Y+2),new Vector2(percentage*textsize*5,textsize-2),barColor);//The bar itself
        Raylib.DrawRectangleLines((int)position.X,(int)position.Y,measurementName.Length*textsize/4*3+measurementLengt.Length*textsize/4*3+textsize*5,textsize+4,Color.Black);
    }
}