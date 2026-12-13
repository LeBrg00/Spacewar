using System.Numerics;
using Raylib_cs;
Raylib.InitWindow(800, 600, "Waa");
Raylib.SetTargetFPS(60);
//List<Projectile> onFieldProjectile;
List<Vector2> menupos=[new(300,200),new(300,290),];
int gamemode=0; //determines game state. If 0 its on the start menu, if 1 the game is on
Menu startmenu=new(); 
Color whiteHalfTransparent = new(255, 255, 255, 90);
int select=1;
bool startSequence=true;
Texture2D spaceship1=Raylib.LoadTexture("ship.png");
Texture2D spaceship2=Raylib.LoadTexture("Droplet.png");
Spaceship Left=new(KeyboardKey.LeftShift,KeyboardKey.W,KeyboardKey.A,KeyboardKey.D,new(100,500),new(50,10),spaceship1);
Spaceship Right=new(KeyboardKey.RightControl,KeyboardKey.Up,KeyboardKey.Left,KeyboardKey.Right,new(700,100),new(650,10),spaceship2);
Rectangle Lefthitbox=new();
Rectangle Righthitbox=new();
while (!Raylib.WindowShouldClose())
{
    Raylib.BeginDrawing();
    Raylib.ClearBackground(Color.Black);
    if (gamemode == 0)
    {
        startmenu.OptionBoxes(menupos,["Start","Exit"],40,whiteHalfTransparent);
        select=startmenu.Select(select,2,0,new Vector2(300,110),90,80);
        if (Raylib.IsKeyPressed(KeyboardKey.Space))
        {
            if (select == 1)
            {
                gamemode=1;
            }
            if (select == 2)
            {
                break;
            }
        }
    }
    if (gamemode == 1)
    {
        if (startSequence == true)
        {
            Left=new(KeyboardKey.LeftShift,KeyboardKey.W,KeyboardKey.A,KeyboardKey.D,new(100,500),new(10,10),spaceship1);
            Right=new(KeyboardKey.RightControl,KeyboardKey.Up,KeyboardKey.Left,KeyboardKey.Right,new(700,100),new(650,10),spaceship2);
            startSequence=false;
        }  
        Lefthitbox=Left.check(Righthitbox,Lefthitbox);
        Righthitbox=Right.check(Righthitbox,Lefthitbox);
    }
    Raylib.EndDrawing();
}
