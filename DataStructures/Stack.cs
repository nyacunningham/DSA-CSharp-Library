namespace DSA.CSharp.DataStructures;

public class Stack<T>
{
    private class Node
    {
        public T Data;
        public Node? Next;

        public Node(T data)
        {
            Data = data;
            Next = null;
        }
    }

    private Node? top;
    private int count;

    public int Count => count;
    public bool IsEmpty => count == 0;

    // Push item onto stack
    public void Push(T data)
    {
        Node newNode = new Node(data);
        newNode.Next = top;
        top = newNode;
        count++;
    }

    // Remove and return top item
    public T Pop()
    {
        if (IsEmpty)
            throw new InvalidOperationException("Stack is empty.");

        T value = top!.Data;
        top = top.Next;
        count--;
        return value;
    }

    // Return top without removing
    public T Peek()
    {
        if (IsEmpty)
            throw new InvalidOperationException("Stack is empty.");

        return top!.Data;
    }

    public override string ToString()
    {
        Node? current = top;
        List<T> values = new();

        while (current != null)
        {
            values.Add(current.Data);
            current = current.Next;
        }

        return string.Join(" -> ", values);
    }
}