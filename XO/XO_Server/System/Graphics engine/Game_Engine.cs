using Raylib_cs;

class Game_Engine
{
    // window data
    Vec2u Window_size;

    // instance checker
    static byte Engine_Instances = 0;

    // functions --------------------------------------

    // cons
    public Game_Engine()
    {
        Window_size = new Vec2u(100, 100);

        // error check
        Engine_Instances++;
        if (Engine_Instances > 1) throw new Exception("Multiple instances of Game engine detected");
    }
    ~Game_Engine() => Close();

     // init engine
    public void Init(uint aWin_Size_X, uint aWin_Size_Y, string aName)
    {
        // set data
        Window_size = new Vec2u(aWin_Size_X, aWin_Size_Y);

        //create window
        Raylib.InitWindow((int)Window_size.X, (int)Window_size.Y, aName);

        // max fps
        Raylib.SetTargetFPS(30);

        // init audio
        Raylib.InitAudioDevice();
    }
    public void Close()
    {
        Raylib.CloseAudioDevice();
        Raylib.CloseWindow();
    }
}

public class Engine_Renderer
{
    static byte Renderer_Instances = 0;

    public Engine_Renderer()
    {
        Renderer_Instances++;

        if (Renderer_Instances > 1)
        throw new Exception("Renderer : Multiple renderers detected");
    }

    public void Begin(Raylib_cs.Color aBg_color)
    {
        // strat drawing mode and clear bg
        Raylib.BeginDrawing();
        Raylib.ClearBackground(aBg_color);
    }
    public void Render()
    {
        Raylib.EndDrawing();
    }

    public void Draw(Rect_Shape aShape)
    {
        Raylib.DrawRectangle(aShape.Pos.X, aShape.Pos.Y, aShape.Size.X, aShape.Size.Y, aShape.Shape_color);
    }
    public void Draw(Circle_Shape aShape)
    {
        Raylib.DrawCircle(aShape.Pos.X, aShape.Pos.Y, aShape.Radius, aShape.Shape_color);
    }
}

public class Rect_Shape
{
    public Vec2i Size = new Vec2i(1,1);
    public Vec2i Pos = new Vec2i(0,0);
    public Raylib_cs.Color Shape_color = Raylib_cs.Color.White;
}
public class Circle_Shape
{
    public int Radius = 1;
    public Vec2i Pos = new Vec2i(0,0);
    public Raylib_cs.Color Shape_color = Raylib_cs.Color.White;
}
