using System.Runtime.InteropServices;
using System.Runtime.Intrinsics.X86;

// unsafe generic (faster is made non generic)
unsafe class My_Stack_Unsafe<T> where T : unmanaged
{
    private T* Data;
    private int Size, Top;

    public bool is_Empty = true;

    // functions ---------------------------------
    public My_Stack_Unsafe(int a_Size)
    {
        // alloc mem
        Size = a_Size;
        Data = (T*)Marshal.AllocHGlobal(Size * sizeof(T));

        // num of elements used
        Top = -1; // index
    }

    public T Peek()
    {
        if (Top == -1)
        {
            Console.WriteLine("Unsafe stack - Top is invalid Peek() falied");
            return new T();
        }
        return Data[Top];
    }

    public void Pop()
    {
        if (Top >= 0)
        Top--;

        if (Top == -1)
        is_Empty = true;  
    }

    public void Add(T a_Val)
    {
        if (is_Empty)
            is_Empty = false;

        // add data in last used index
            Data[++Top] = a_Val;

        // re size if needed
        if (Top == Size - 1)
            Re_Size();
    }

    private void Re_Size()
    {
        // new array with double size
        Size *= 2;
        T* Temp = (T*)Marshal.AllocHGlobal(Size * sizeof(T));

        // copy all elements
        for (int i = 0; i < Size / 2; i++)
            Temp[i] = Data[i];

        // free old array mem
        Marshal.FreeHGlobal((IntPtr)(Data));

        // set new as main
        Data = Temp;
    }

    private void Dispose()
    {
        if (Data != null)
        {
            Marshal.FreeHGlobal((IntPtr)Data);
            Data = null;
        }
    }

    public void Clear()
    {
        Top = -1;
        is_Empty = true;
    }

    ~My_Stack_Unsafe() => Dispose();
}

// safe generic
class My_Stack_Safe<T>
{
    private T[] Data;
    private int Size, Top;

    bool Is_empty = true;

    // functions ---------------------------------
    public My_Stack_Safe(int a_Size)
    {
        // alloc mem
        Size = a_Size;
        Data = new T[Size];

        // num of elements used
        Top = -1; // index
    }

    public T Peek()
    {
        return Data[Top];
    }

    public void Pop()
    {
        if (Top >= 0)
        {
            Top--;
        }

        if (Top == -1)
            Is_empty = true;
    }

    public void Add(T a_Val)
    {
        if (Is_empty)
            Is_empty = false;

        // add data in last used index
            Data[++Top] = a_Val;

        // re size if needed
        if (Top == Size - 1)
            Re_Size();
    }

    private void Re_Size()
    {
        // new array with double size
        Size *= 2;
        T[] Temp = new T[Size];

        // copy all elements
        for (int i = 0; i < Size / 2; i++)
            Temp[i] = Data[i];

        // set new as main
        Data = Temp;
    }

    public void Clear()
    {
        Top = -1;
        Is_empty = true;
    }
}