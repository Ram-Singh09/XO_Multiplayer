public enum XO_Bit : UInt16
{
    // verticals
    V_Left = (1 | (1 << 3)) | (1 << 6),
    V_MID = ((1 << 1) | (1 << 4)) | (1 << 7),
    V_Right = ((1 << 2) | (1 << 5)) | (1 << 8),

    // horizontals
    H_Left = (1 | (1 << 1)) | (1 << 2),
    H_MID = ((1 << 3) | (1 << 4)) | (1 << 5),
    H_Right = ((1 << 6) | (1 << 7)) | (1 << 8),

    // diagonals
    LR = (1 | (1 << 4)) | (1 << 8), // left to right
    RL = ((1 << 2) | (1 << 4)) | (1 << 6) // right to left

}

public class XO__State
{
    private UInt16 X_State = 0, O_State = 0;
    public char[] State_view = null;
    private readonly UInt16[] Win_conditions;

    // FUnctions ------------------------------

    // cons
    public XO__State()
    {
        // init view
        State_view = new char[9];

        for (int i = 0; i < 9; i++)
            State_view[i] = i.ToString()[0];

        // store all win conditions
        Win_conditions = new UInt16[]
        {
            (UInt16)XO_Bit.V_Left, (UInt16)XO_Bit.V_MID, (UInt16)XO_Bit.V_Right,
            (UInt16)XO_Bit.H_Left, (UInt16)XO_Bit.H_MID, (UInt16)XO_Bit.H_Right,
            (UInt16)XO_Bit.LR, (UInt16)XO_Bit.RL
        };
    }

    // control
    public bool Set_Value(char aPlayer, byte aIndex)
    {
        // check if cell isempty or not
        bool Cell_empty =
        (X_State & (1 << aIndex)) == 0 &&
        (O_State & (1 << aIndex)) == 0;

        // repeat turn
        if (!Cell_empty)
            return false;

        // for writing X
        if (aPlayer == 'x')
        {
            X_State |= (UInt16)(1 << aIndex);
            State_view[aIndex] = 'X';

            return true;
        }

        // for writing O
        O_State |= (UInt16)(1 << aIndex);
        State_view[aIndex] = 'O';

        return true;
    }

    public char Take_Input()
    {
        return Console.ReadLine()[0];
    }
    
    public char Win_Check()
    {
        for (int i = 0; i < Win_conditions.Length; i++)
        {
            if ((X_State & Win_conditions[i]) == Win_conditions[i])
                return 'x';

            if ((O_State & Win_conditions[i]) == Win_conditions[i])
                return 'o';

            if ((X_State ^ O_State) == 0b111111111)
                return 't';

        }

        return '~';
    }
}

public class XO_Game
{
    // main state
    private XO__State State = null;


    // Functions -----------------------------
    public XO_Game()
    {
        // create state
        State = new XO__State();

    }

    // return  false if turn not needed to chnage
    public bool Input_Index(char aPlayer, byte aIndex)
    {
        // make it smaller
        aPlayer = char.ToLower(aPlayer);

        // wrong player char
        if ((aPlayer != 'x' && aPlayer != 'o') || aIndex > 8)
        {
            Console.WriteLine("wrong player char or index = " + aPlayer + " {0}", aIndex);
            return false;
        }

        // return false if move is wrong so repeat same turn
        return State.Set_Value(aPlayer, aIndex);
    }

    public void Print_Board()
    {
        Console.Clear();
        for (int i = 0; i < 9; i++)
        {
            // chnage lines
            Console.Write((i % 3 == 0) ? "\n" : "");

            // char
            Console.Write(State.State_view[i]);

            // vertical lines
            if (i % 3 != 2)
                Console.Write('|');

            // horizontal lines
            if (i == 2 || i == 5)
            {
                Console.WriteLine("");
                Console.Write("-+-+-");
            }
        }
    }

    public bool Get_Winner()
    {
        bool Game_over = false;

        switch (State.Win_Check())
        {
            case 'x':
                Game_over = true;
                Print_Board();
                Console.WriteLine("\nX won the game");
                break;

            case 'o':
                Game_over = true;
                Print_Board();
                Console.WriteLine("\nO won the game");
                break;

            case 't':
                Game_over = true;
                Print_Board();
                Console.WriteLine("\nGame tied\n");
                break;
        }

        // ask if want to reset game
        if (Game_over)
        {
            Console.WriteLine("do you want to reset\n type y for yes or e for exit");

            // reset condition
            if (Console.ReadLine().ToLower() == "y")
            {
                Reset();
                return false;
            }

            return true; // to exit program
        }

        return false;
    }

    public void Reset()
    {
        State = new XO__State();
        GC.Collect();
    }
}

