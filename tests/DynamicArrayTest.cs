using System;
using Xunit;

public class DynamicArrayTest
{
   [Fact]
   public void ShouldNotBeNull()
   {
      DynamicArray testArray = new(capacity: 1);

      Assert.NotNull(testArray);
   }

   [Fact]
   public void ShouldBeEmpty_SizeEqualsZero()
   {
      DynamicArray testArray = new(capacity: 1);
      Assert.Equal(0, testArray.GetSize());
   }

   [Fact]
   public void ShouldReturnSizeAndCapacity()
   {
      DynamicArray testArray = new(capacity: 1);

      var size = testArray.GetSize();
      var capacity = testArray.GetCapacity();

      Assert.Equal(0, size);
      Assert.Equal(1, capacity);
   }

   [Fact]
   public void ShouldPushBackElementAtEnd()
   {
      DynamicArray testArray = new(capacity: 1);

      testArray.PushBack(34);
      Assert.Equal(34, testArray.Get(0));
   }

   [Fact]
   public void ShouldReturnCurrentElementAtIndex()
   {
      DynamicArray testArray = new(capacity: 5);

      testArray.PushBack(14);
      testArray.PushBack(24);
      testArray.PushBack(34);
      testArray.PushBack(44);
      testArray.PushBack(54);
      var newTestArrayCapacity = testArray.GetCapacity();


      Assert.NotEqual(1, newTestArrayCapacity);
   }


   [Fact]
   public void ShouldUpdateElementUsingSet()
   {
      DynamicArray testArray = new(capacity: 1);

      var expected = 415;
      var index = 0;

      testArray.Set(index, expected);

      Assert.Equal(expected, testArray.Get(index));
   }

   [Fact]
   public void ShouldMaintainElementsAfterResize()
   {
      DynamicArray testArray = new(capacity: 5);

      testArray.PushBack(14);
      testArray.PushBack(24);
      testArray.PushBack(34);
      testArray.PushBack(44);
      testArray.PushBack(54);

      testArray.Resize();

      Assert.Equal(14, testArray.Get(0));
      Assert.Equal(24, testArray.Get(1));
      Assert.Equal(34, testArray.Get(2));
      Assert.Equal(44, testArray.Get(3));
      Assert.Equal(54, testArray.Get(4));
   }


   [Fact]
   public void ShouldResizeMultipleTimes()
   {
      DynamicArray testArray = new(capacity: 1);

      
      testArray.Resize();
      Assert.Equal(2, testArray.GetCapacity());

      testArray.Resize();
      Assert.Equal(4, testArray.GetCapacity());

      testArray.Resize();
      Assert.Equal(8, testArray.GetCapacity());

      testArray.Resize();
      Assert.Equal(16, testArray.GetCapacity());
   }

   [Fact]
   public void ShouldReturnCorrectSizeAfterMultiplePushes()
   {
      DynamicArray testArray = new(capacity: 5);

      testArray.PushBack(34);
      Assert.Equal(1, testArray.GetSize());

      testArray.PushBack(34);
      Assert.Equal(2, testArray.GetSize());

      testArray.PushBack(34);
      Assert.Equal(3, testArray.GetSize());

      testArray.PushBack(34);
      Assert.Equal(4, testArray.GetSize());

      testArray.PushBack(34);
      Assert.Equal(5, testArray.GetSize());
   }

   [Fact]
   public void ShouldReturnLastElementOnPop()
   {
      DynamicArray testArray = new(capacity: 2);

      testArray.PushBack(34);
      testArray.PushBack(515);

      var firstPoppedElement = testArray.PopBack();
      Assert.Equal(515, firstPoppedElement);
      Assert.Equal(1, testArray.GetSize());

      var secondPoppedElement = testArray.PopBack();
      Assert.Equal(34, secondPoppedElement);
      Assert.Equal(0, testArray.GetSize());
   }

   [Fact]
   public void ShouldDecrementSizeOnPop()
   {
      DynamicArray testArray = new(capacity: 2);

      testArray.PushBack(34);
      testArray.PushBack(515);

      testArray.PopBack();
      Assert.Equal(1, testArray.GetSize());

      testArray.PopBack();
      Assert.Equal(0, testArray.GetSize());
   }


   [Fact]
   public void ShouldOverwriteLastIndexCorrectly()
   {
      DynamicArray testArray = new(capacity: 5);

      testArray.PushBack(14);
      testArray.PushBack(24);
      testArray.PushBack(34);
      testArray.PushBack(44);
      testArray.PushBack(54);

      testArray.Set(testArray.GetSize() - 1, 5151);

      Assert.Equal(5151, testArray.Get(4));
   }

   [Fact]
   public void ShouldCorrectlyPushAfterPop()
   {
      DynamicArray testArray = new(capacity: 2);
      testArray.PushBack(10);
      testArray.PushBack(20);
      testArray.PopBack(); // Size is now 1, 20 is still in memory at index 1

      testArray.PushBack(30); // Should overwrite 20 at index 1

      Assert.Equal(2, testArray.GetSize());
      Assert.Equal(30, testArray.Get(1));
   }

   [Fact]
   public void ShouldHandleZeroInitialCapacity()
   {
      // If your code assumes capacity > 0, this might crash or loop infinitely
      DynamicArray testArray = new(capacity: 0);
      testArray.PushBack(1);

      Assert.Equal(1, testArray.GetSize());
      Assert.True(testArray.GetCapacity() > 0);
   }

   [Fact]
   public void ShouldAutomaticallyResizeWhenFull()
   {
      DynamicArray testArray = new(capacity: 2);
      testArray.PushBack(1);
      testArray.PushBack(2);

      // This third push should trigger the internal Resize() automatically
      testArray.PushBack(3);

      Assert.Equal(3, testArray.GetSize());
      Assert.Equal(4, testArray.GetCapacity());
   }

   [Fact]
   public void ShouldThrowException_WhenAccessingIndexGreaterOrEqualToSize()
   {
      // Arrange: Create an array with more capacity than size
      DynamicArray testArray = new(capacity: 10);
      testArray.PushBack(100);
      testArray.PushBack(200);

      // Act & Assert
      // Index 2 is within Capacity (10) but NOT within Size (2)
      Assert.Throws<IndexOutOfRangeException>(() => testArray.Get(2));
   }

   [Fact]
   public void ShouldThrowException_WhenAccessingIndexThatWasJustPopped()
   {
      // Arrange
      DynamicArray testArray = new(capacity: 5);
      testArray.PushBack(10);
      testArray.PushBack(20);

      // Act
      testArray.PopBack(); // Size is now 1

      // Assert
      // Index 1 was valid a moment ago, but shouldn't be now
      Assert.Throws<IndexOutOfRangeException>(() => testArray.Get(1));
   }
   
   [Fact]
   public void ShouldThrowException_WhenAccessingEmptyArray()
   {
       DynamicArray testArray = new(capacity: 100);
   
       // Index 0 exists in memory, but the "list" is empty
       Assert.Throws<IndexOutOfRangeException>(() => testArray.Get(0));
   }
}
