using System.Numerics;
using Raylib_cs;
Raylib.InitWindow(800, 600, "Waa");
Raylib.SetTargetFPS(60);
//List<Projectile> onFieldProjectile;
List<Vector2> menupos=[new(300,200),new(300,290),];
List<Vector2> title=[new(200,50)];
int gamemode=0; //determines game state. If 0 its on the start menu, if 1 the game is on
int victory=1;
string win="";
Menu startmenu=new(); 
Color whiteHalfTransparent = new(255, 255, 255, 90);
int select=1;
bool startSequence=true;
Texture2D spaceship1=Raylib.LoadTexture("ship.png");
Texture2D spaceship2=Raylib.LoadTexture("Droplet.png");
Spaceship Left=new(KeyboardKey.LeftShift,KeyboardKey.W,KeyboardKey.A,KeyboardKey.D,new(100,500),new(50,10),spaceship1);
Spaceship Right=new(KeyboardKey.RightControl,KeyboardKey.Up,KeyboardKey.Left,KeyboardKey.Right,new(700,100),new(650,10),spaceship2);
Vector2 Lefthitbox=new();
Vector2 Righthitbox=new();
while (!Raylib.WindowShouldClose())
{
    Raylib.BeginDrawing();
    Raylib.ClearBackground(Color.Black);
    if (gamemode == 0)
    {
        startmenu.OptionBoxes(title,["Space War"],80,Color.Black);
        startmenu.OptionBoxes(menupos,["Start","Exit"],40,whiteHalfTransparent);
        select=startmenu.Select(select,2,0,new Vector2(300,110),90,80);
        if (Raylib.IsKeyPressed(KeyboardKey.Space))
        {
            if (select == 1)
            {
                gamemode=1;
                startSequence=true;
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
        if (Right.overlap2(Righthitbox,Lefthitbox) == 1||Left.overlap2(Righthitbox,Lefthitbox)==1)
        {
            gamemode=2;
            victory=1;
        }
        if (Right.overlap2(Righthitbox,Lefthitbox) == 2||Left.overlap2(Righthitbox,Lefthitbox)==2)
        {
            gamemode=2;
            victory=2;
        }
    }
    if (gamemode==2)
    {
        if (victory == 1)
        {
            win="Right player won";
        }
        else if (victory == 2)
        {
            win="Left player won";
        }
        startmenu.OptionBoxes([new(75,50)],[win],80,Color.Black);
        startmenu.OptionBoxes(menupos,["Main menu","Exit"],40,whiteHalfTransparent);
        select=startmenu.Select(select,2,0,new Vector2(300,110),90,80);
        if (Raylib.IsKeyPressed(KeyboardKey.Space))
        {
            if (select == 1)
            {
                gamemode=0;
            }
            if (select == 2)
            {
                break;
            }
        }
    }
    Raylib.EndDrawing();
}
