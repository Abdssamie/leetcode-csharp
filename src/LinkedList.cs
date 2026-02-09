using System;
using System.Globalization;

public class LinkedList
{
   private Node? _head;
   private Node? _tail;
   private int _size = 0;

   public int Get(int idx)
   {
      if (idx == -1 && _head != null) return _head.Val;

      if (idx < 0 || idx >= _size)
      {
         return -1;
      }
      Node? currentNode = _head;

      for (var i = 0; i < idx; i++)
      {
         currentNode = currentNode?.Next;
      }

      return currentNode?.Val ?? -1;
   }

   public void InsertHead(int val)
   {
      Node tempNode = new(val)
      {
         Next = _head
      };

      _head = tempNode;

      _tail ??= _head;

      _size++;
   }

   public void InsertTail(int val)
   {
      var newTempNode = new Node(val);

      if (_tail == null)
      {
         _tail = newTempNode;
         _head = newTempNode;
      }
      else
      {
         _tail.Next = newTempNode;
         _tail = newTempNode;
      }

      _size++;
   }

   public bool Remove(int idx)
   {
      if (idx < 0 || idx >= _size || _head == null) return false;

      if (idx == 0)
      {
         _head = _head?.Next;
         if (_head == null) _tail = null;
      }
      else
      {
         Node? prevNode = _head;

         for (var i = 0; i < idx - 1; i++)
         {
            prevNode = prevNode?.Next;
         }

         prevNode?.Next = prevNode?.Next?.Next;

      }

      _size++;
      return true;
   }

   public int[] GetValues()
   {
      var values = new int[_size];

      if (_head == null) return values;

      values[0] = _head.Val;

      var currentNode = _head;
      for (var i = 1; i < _size; i++)
      {
         currentNode = currentNode?.Next;

         if (currentNode == null) return values;
         values[i] = currentNode.Val;
      }

      return values;
   }

   private class Node(int val)
   {
      public int Val = val;
      public Node? Next;

   }
}
