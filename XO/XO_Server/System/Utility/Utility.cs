using System;
using System.Diagnostics;

public static class Utility
{
    private static float X, Y;
    private static Random Rand = new Random();

    public static int Index2d_To_1d(Vec2i Index)
    {
        return (Index.X + Index.Y * 8);
    }
    public static Vec2i Index2d(Vec2i Tile_size, Vec2f Pos)
    {
        return new Vec2i((int)(Pos.X / Tile_size.X), (int)(Pos.Y / Tile_size.Y));
    }
    public static float Distance(Vec2f Pos_a, Vec2f Pos_b)
    {
        X = Pos_b.X - Pos_a.X;
        Y = Pos_b.Y - Pos_a.Y;

        return (float)Math.Sqrt(X * X - Y * Y);
    }
    public static float Map(float val, float s1, float e1, float s2, float e2)
    {
        return ((val - s1) / (e1 - s1) * (e2 - s2) + s2);
    }
    public static int Random_Lite()
    {
        int temp_num = Rand.Next();

        temp_num ^= temp_num << 13;
        temp_num ^= temp_num >> 17;
        temp_num ^= temp_num << 5;

        return temp_num;
    }

    public static int Search(int[] Arr, int Val)
    {
        if (Arr is null || Arr.Length < 1)
            return -1;

        // vars
        long Min_index = 0, Max_index = Arr.Length - 1, Mid;
        int Temp; // vale of mid index

        // find val
        while (Min_index <= Max_index)
        {
            // calculate mid index
            Mid = Min_index + ((Max_index - Min_index) >> 1);
            Temp = Arr[Mid];

            // return if val found
            if (Temp == Val)
                return (int)Mid;

            if (Temp < Val)
                Min_index = Mid + 1;

            else
                Max_index = Mid - 1;

            //Temp = (int)(Temp < Val ? Min_index = Mid + 1 : Max_index = Mid - 1);
        }

        // val does not exists
        return -1;
    }
}

public class FPS_Limiter
{
    // Vars
    private Stopwatch Clock = new Stopwatch();
    private float Fps_time = 0.0f;

    // Funcs
    public FPS_Limiter(float aFps_count)
    {
        Clock.Start();
        Fps_time = (1000.0f / aFps_count);
    }

    public void Limit()
    {
        // sleeper
        while (Clock.ElapsedMilliseconds < Fps_time - 15.0f)
            Thread.Sleep((int)(Fps_time - Clock.ElapsedMilliseconds));

        // prcise waiting
        while (Clock.ElapsedMilliseconds < Fps_time) ;

        // reset
        Clock.Restart();
    }
}