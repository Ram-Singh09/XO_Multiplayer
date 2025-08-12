using System.Reflection.Metadata;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

class P_Queue_Struct<T>
{
    public int Priority_val = -1;
    public T Data;
}

public class Safe_Priority_Min_Queue<T>
{
    // main data
    P_Queue_Struct<T>[] Elements;
    P_Queue_Struct<T> Temp_element;

    // helper
    int Size_used = 0, Top = 0, Temp = 0,
    Left = 0, Right = 0, Smallest = 0,
    Parent = 0, Child = 0;

    // functions ----------------------------------
    public Safe_Priority_Min_Queue(int a_Size)
    {
        Elements = new P_Queue_Struct<T>[a_Size];
        Size_used = 0;

        // init all objects
        for (int i = 0; i < Elements.Length; i++)
            Elements[i] = new P_Queue_Struct<T>();
    }

    public void Add(T a_Val, int a_Priority)
    {
        // error check
        if (a_Val == null)
        return;

        // resize
        if (Size_used == Elements.Length)
            Resize();

        // increase size used
        Child = Size_used++;

        // add element in last
        Elements[Size_used - 1].Data = a_Val;
        Elements[Size_used - 1].Priority_val = a_Priority;

        // swap for best priority
        while (Child > 0)
        {
            // get parrent index
            Parent = (Child - 1) / 2;

            // check for swaping
            if (Elements[Parent].Priority_val < Elements[Child].Priority_val)
                break;

            // swap val if parrent is higher than child
            Swap(Parent, Child);
            Child = Parent;

        }
    }

    public void Pop()
    {
        // reduce size
        Size_used--;

        // error check
        if (Size_used < 1)
            return;

        // set last element 1st
        Elements[0] = Elements[Size_used - 1];
        Parent = 0;

        while (true)
        {
            // get children
            Left = Parent * 2 + 1;
            Right = Parent * 2 + 2;
            Temp = Parent;

            if (Left < Size_used && Elements[Left].Priority_val < Elements[Temp].Priority_val)
                Temp = Left;

            if (Right < Size_used && Elements[Right].Priority_val < Elements[Temp].Priority_val)
                Temp = Right;

            if (Parent == Temp) break;

            Swap(Parent, Temp);
            Parent = Temp;
        }

    }

    public T Peek()
    {
        if (Elements[0] == null)
            throw new InvalidOperationException("Queue is empty");

        return Elements[0].Data;
    }

    private void Resize()
    {
        // is removing poped was enough
        if (Remove_Poped())
            return;

        // create larger array
        P_Queue_Struct<T>[] Temp_holder = new P_Queue_Struct<T>[Elements.Length * 2];

        // init all elememnts
        for (int i = 0; i < Size_used; i++)
        Temp_holder[i] = Elements[i];

        // create rest 
        for (int i = Size_used; i < Temp_holder.Length; i++)
            Temp_holder[i] = new P_Queue_Struct<T>();

        // assign
        Elements = Temp_holder;
        Temp_holder = null;

        // let gc collect mem
        GC.Collect();
    }

    private bool Remove_Poped()
    {
        // if freed up spce will not be more than 25% then double size
        if (Size_used - Top > Elements.Length / 4)
            return false;

        // create new array
        P_Queue_Struct<T>[] Temp_holder = new P_Queue_Struct<T>[Elements.Length];

        // init all elememnts
        for (int i = 0; i < Temp_holder.Length; i++)
            Temp_holder[i] = new P_Queue_Struct<T>();

        // copy elements to new array
        Array.Copy(Elements, Top, Temp_holder, 0, Elements.Length - Top);

        // release old array
        Elements = Temp_holder;

        // recalculate size used and reset top
        Size_used -= Top;
        Top = 0;

        // let gc collect mem
        GC.Collect();

        return true;
    }

    private void Swap(int i, int j)
    {
        Temp_element = Elements[i];
        Elements[i] = Elements[j];
        Elements[j] = Temp_element;
    }
}

// -------------------------------------------------------------------
unsafe struct Unsafe_P_Queue_Struct<T> where T : unmanaged
{
    public int Priority_val = -1;
    public T Data;

    public Unsafe_P_Queue_Struct(T a_Data, int a_Priority_val)
    {
        Data = a_Data;
        Priority_val = a_Priority_val;
    }
}

unsafe public class Unsafe_Priority_Min_Queue<T> where T : unmanaged
{
    // main data
    Unsafe_P_Queue_Struct<T>* Elements;
    Unsafe_P_Queue_Struct<T>* Temp_element;

    int Size = 0;

    // helper
    int Size_used = 0, Top = 0, Temp = 0,
    Left = 0, Right = 0, Smallest = 0,
    Parent = 0, Child = 0;

    // functions ----------------------------------
    public Unsafe_Priority_Min_Queue(int a_Size)
    {
        // create
        Elements = (Unsafe_P_Queue_Struct<T>*)Marshal.AllocHGlobal(sizeof(Unsafe_P_Queue_Struct<T>) * a_Size);
        Size_used = 0;
        Size = a_Size;

        Temp_element = (Unsafe_P_Queue_Struct<T>*)Marshal.AllocHGlobal(sizeof(Unsafe_P_Queue_Struct<T>));
    }

    ~Unsafe_Priority_Min_Queue()
    {
        Marshal.FreeHGlobal((nint)Elements);
        Marshal.FreeHGlobal((nint)Temp_element);
    }

    public void Add(T a_Val, int a_Priority)
    {
        // increase size used
        Child = Size_used++;

        // add element in last
        Elements[Size_used - 1].Data = a_Val;
        Elements[Size_used - 1].Priority_val = a_Priority;

        // swap for best priority
        while (Child > 0)
        {
            // get parrent index
            Parent = (Child - 1) / 2;

            // check for swaping
            if (Elements[Parent].Priority_val < Elements[Child].Priority_val)
                break;

            // swap val if parrent is higher than child
            Swap(Parent, Child);
            Child = Parent;

        }

        // resize
        if (Size_used == Size)
            Resize();
    }

    public void Pop()
    {
        // reduce size
        Size_used--;

        // set last element 1st
        Elements[0] = Elements[Size_used - 1];
        Parent = 0;

        while (true)
        {
            // get children
            Left = Parent * 2 + 1;
            Right = Parent * 2 + 2;
            Temp = Parent;

            if (Left < Size_used && Elements[Left].Priority_val < Elements[Temp].Priority_val)
                Temp = Left;

            if (Right < Size_used && Elements[Right].Priority_val < Elements[Temp].Priority_val)
                Temp = Right;

            if (Parent == Temp) break;

            Swap(Parent, Temp);
            Parent = Temp;
        }

    }

    public T Peek()
    {
        return Elements[0].Data;
    }

    private void Resize()
    {
        // create larger array
        Size *= 2;
        Unsafe_P_Queue_Struct<T>* Temp_holder = (Unsafe_P_Queue_Struct<T>*)Marshal.AllocHGlobal(sizeof(Unsafe_P_Queue_Struct<T>) * Size);

        // copy elememnts
        for (int i = 0; i < Size / 2; i++)
            Temp_holder[i] = Elements[i];

        // assign
        Elements = Temp_holder;
        Temp_holder = null;

    }

    private void Swap(int i, int j)
    {
        *Temp_element = Elements[i];
        Elements[i] = Elements[j];
        Elements[j] = *Temp_element;
    }
}