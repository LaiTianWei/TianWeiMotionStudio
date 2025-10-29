namespace iPEBGMotionStudio.Models;

public class ListEx<T> : List<T>
{

    public ListEx()
    {
        
    }

    public ListEx(int initCount)
    {
        for (int i = 0; i < initCount; i++)
        {
            Add(default!);
        }
    }


    public override string ToString()
    {
        return string.Join("-", this);
    }
}
