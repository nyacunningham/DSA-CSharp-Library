namespace DSA.CSharp.DataStructures;

public class Queue<T>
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

    private Node? front;
    private Node? rear;
    private int count;

    public int Count => count;
    public bool IsEmpty => count == 0;

    // Add to rear
    public void Enqueue(T data)
    {
        Node newNode = new Node(data);

        if (rear == null)
            front = rear = newNode;
        else
        {
            rear.Next = newNode;
            rear = newNode;
        }

        count++;
    }

    // Remove from front
    public T Dequeue()
    {
        if (IsEmpty)
            throw new InvalidOperationException("Queue is empty.");

        T value = front!.Data;
        front = front.Next;

        if (front == null)
            rear = null;

        count--;
        return value;
    }

    // View front without removing
    public T Peek()
    {
        if (IsEmpty)
            throw new InvalidOperationException("Queue is empty.");

        return front!.Data;
    }

    public override string ToString()
    {
        Node? current = front;
        List<T> values = new();

        while (current != null)
        {
            values.Add(current.Data);
            current = current.Next;
        }

        return string.Join(" <- ", values);
    }
}