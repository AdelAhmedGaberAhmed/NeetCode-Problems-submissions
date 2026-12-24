public class DynamicArray
{

    private int[] arr;
private int capacity;
private int size;
    
    public DynamicArray(int capacity) 
    {
     this.capacity = capacity;
    arr = new int[capacity];
    size = 0;   
    }

    public int Get(int i)
    {
        return arr[i];

    }

    public void Set(int i, int n) 
    {
        arr[i] = n;

    }

    public void PushBack(int n) 
    {
        if (size == capacity)
        Resize();

        arr[size] = n;
         size ++;

    }

    public int PopBack() 
    {
       if (size == 0)
       throw new Exception("Array is empty");

       int last = arr[size -1];
       size--;
       return last;
    }

    private void Resize()
    {
        capacity*= 2;
       int [] arr2 = new int [capacity] ;

       for (int i = 0; i < size ; i++)
       {
            arr2[i] = arr[i];
       }

       arr = arr2 ;

    }

    public int GetSize() 
    {
        return size ;
    }

    public int GetCapacity()
    {
        return capacity;

    }
}
