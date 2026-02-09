using Xunit;

public class LinkedListTest
{
    [Fact]
    public void Get_WithValidIndex_ReturnsCorrectValue()
    {
        var linkedList = new LinkedList();
        linkedList.InsertTail(10);
        linkedList.InsertTail(20);
        linkedList.InsertTail(30);
        
        Assert.Equal(10, linkedList.Get(0));
        Assert.Equal(20, linkedList.Get(1));
        Assert.Equal(30, linkedList.Get(2));
    }

    [Fact]
    public void Get_WithOutOfBoundsIndex_ReturnsNegativeOne()
    {
        var linkedList = new LinkedList();
        linkedList.InsertTail(5);
        
        Assert.Equal(-1, linkedList.Get(10));
    }

    [Fact]
    public void Get_WithNegativeIndex_ReturnsHeadValue()
    {
        var linkedList = new LinkedList();
        linkedList.InsertHead(42);
        
        Assert.Equal(42, linkedList.Get(-1));
    }

    [Fact]
    public void InsertHead_SingleValue_InsertsAtBeginning()
    {
        var linkedList = new LinkedList();
        linkedList.InsertHead(100);
        
        Assert.Equal(100, linkedList.Get(0));
    }

    [Fact]
    public void InsertHead_MultipleValues_InsertsInCorrectOrder()
    {
        var linkedList = new LinkedList();
        linkedList.InsertHead(1);
        linkedList.InsertHead(2);
        linkedList.InsertHead(3);
        
        Assert.Equal(3, linkedList.Get(0));
        Assert.Equal(2, linkedList.Get(1));
        Assert.Equal(1, linkedList.Get(2));
    }

    [Fact]
    public void InsertTail_SingleValue_InsertsAtEnd()
    {
        var linkedList = new LinkedList();
        linkedList.InsertTail(50);
        
        Assert.Equal(50, linkedList.Get(0));
    }

    [Fact]
    public void InsertTail_MultipleValues_InsertsInCorrectOrder()
    {
        var linkedList = new LinkedList();
        linkedList.InsertTail(1);
        linkedList.InsertTail(2);
        linkedList.InsertTail(3);
        
        Assert.Equal(1, linkedList.Get(0));
        Assert.Equal(2, linkedList.Get(1));
        Assert.Equal(3, linkedList.Get(2));
    }

    [Fact]
    public void InsertHead_AndInsertTail_MixedOperations()
    {
        var linkedList = new LinkedList();
        linkedList.InsertTail(5);
        linkedList.InsertHead(10);
        linkedList.InsertTail(15);
        linkedList.InsertHead(20);
        
        Assert.Equal(20, linkedList.Get(0));
        Assert.Equal(10, linkedList.Get(1));
        Assert.Equal(5, linkedList.Get(2));
        Assert.Equal(15, linkedList.Get(3));
    }

    [Fact]
    public void Remove_WithValidIndex_RemovesElement()
    {
        var linkedList = new LinkedList();
        linkedList.InsertTail(1);
        linkedList.InsertTail(2);
        linkedList.InsertTail(3);
        
        bool result = linkedList.Remove(1);
        
        Assert.True(result);
    }

    [Fact]
    public void Remove_WithOutOfBoundsIndex_ReturnsFalse()
    {
        var linkedList = new LinkedList();
        linkedList.InsertTail(1);
        
        bool result = linkedList.Remove(10);
        
        Assert.False(result);
    }

    [Fact]
    public void Remove_WithEmptyList_ReturnsFalse()
    {
        var linkedList = new LinkedList();
        
        bool result = linkedList.Remove(0);
        
        Assert.False(result);
    }

    [Fact]
    public void Get_AfterMultipleInsertions_ReturnsCorrectSequence()
    {
        var linkedList = new LinkedList();
        linkedList.InsertTail(7);
        linkedList.InsertTail(8);
        linkedList.InsertTail(9);
        linkedList.InsertHead(6);
        
        Assert.Equal(6, linkedList.Get(0));
        Assert.Equal(7, linkedList.Get(1));
        Assert.Equal(8, linkedList.Get(2));
        Assert.Equal(9, linkedList.Get(3));
    }

    [Fact]
    public void Get_WithZeroIndex_ReturnsHeadValue()
    {
        var linkedList = new LinkedList();
        linkedList.InsertHead(99);
        linkedList.InsertTail(88);
        
        Assert.Equal(99, linkedList.Get(0));
    }
}
