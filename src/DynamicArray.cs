using System;

public interface IDynamicArray
{
   /// <summary>
   /// Will return the element at index i.
   /// Assume that index i is valid
   /// </summary>
   public int Get(int i);

   /// <summary>
   /// Will set the element at index i to n.
   /// Assume that index i is valid
   /// </summary>
   public void Set(int i, int n);

   /// <summary>
   /// Will push the the element n to the end
   /// of the array.
   /// </summary>
   public void PushBack(int n);

   /// <summary>
   /// Will pop and return the element at the end of
   /// the array.
   /// Assumes that the array is non-empty
   /// </summary>
   public int PopBack();

   /// <summary>
   /// Will double the capacity of the array
   /// </summary>
   public void Resize();

   /// <summary>
   /// Will return the number of elements in the array
   /// </summary>
   public int GetSize();


   /// <summary>
   /// Will return the capacity of the array
   /// </summary>
   public int GetCapacity();
}

public class DynamicArray(int capacity) : IDynamicArray
{
   private int[] _array = new int[capacity];
   private int _size = 0;

   /// <inheritdoc/>
   public int Get(int i)
   {
      if (i < GetSize())
      {
         return _array[i];
      }
      else
      {
         throw
         new IndexOutOfRangeException(
            $"Invalid index provided. Excceded size {GetSize()}"
         );
      }
   }

   /// <inheritdoc/>
   public int GetCapacity() => _array.Length;

   public int GetSize() => _size;

   public int PopBack()
   {
      _size--;
      return _array[_size];
   }

   /// <inheritdoc/>
   public void PushBack(int n)
   {
      if (GetSize() >= GetCapacity())
      {
         Resize();
      }
      _array[_size] = n;
      _size++;
   }

   /// <inheritdoc/>
   public void Resize()
   {
      int newCapacity;
      
      if (GetCapacity() != 0) {
         newCapacity = GetCapacity() * 2;
      } else {
         newCapacity = 1;
      } 
      
      var newArray = new int[newCapacity];
      for (var i = 0; i < _size; i++)
      {
         newArray[i] = _array[i];
      }
      _array = newArray;
   }

   /// <inheritdoc/>
   public void Set(int i, int n)
   {
      if (i < GetCapacity()) {
         _array[i] = n;
         _size++;
      } else {
         throw new IndexOutOfRangeException("Invalid index provided. Array size exceeded");
      }
   }
}
