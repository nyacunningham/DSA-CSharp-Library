namespace DSA.CSharp.DataStructures;

public class SinglyLinkedList<T>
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

    private Node? head;
    private Node? tail;
    private int count;

    public int Count => count;

    // Add to end
    public void AddLast(T data)
    {
        Node newNode = new Node(data);

        if (head == null)
            head = tail = newNode;
        else
        {
            tail!.Next = newNode;
            tail = newNode;
        }

        count++;
    }

    // Add to beginning
    public void AddFirst(T data)
    {
        Node newNode = new Node(data);

        if (head == null)
            head = tail = newNode;
        else
        {
            newNode.Next = head;
            head = newNode;
        }

        count++;
    }

    // Remove first occurrence
    public bool Remove(T data)
    {
        if (head == null) return false;

        if (head.Data!.Equals(data))
        {
            head = head.Next;
            if (head == null) tail = null;
            count--;
            return true;
        }

        Node? current = head;

        while (current.Next != null)
        {
            if (current.Next.Data!.Equals(data))
            {
                current.Next = current.Next.Next;

                if (current.Next == null)
                    tail = current;

                count--;
                return true;
            }

            current = current.Next;
        }

        return false;
    }

    // Check if exists
    public bool Contains(T data)
    {
        Node? current = head;

        while (current != null)
        {
            if (current.Data!.Equals(data))
                return true;

            current = current.Next;
        }

        return false;
    }

    // Reverse the list
    public void Reverse()
    {
        Node? prev = null;
        Node? current = head;
        tail = head;

        while (current != null)
        {
            Node? next = current.Next;
            current.Next = prev;
            prev = current;
            current = next;
        }

        head = prev;
    }

    // Convert to string for debugging
    public override string ToString()
    {
        Node? current = head;
        List<T> values = new();

        while (current != null)
        {
            values.Add(current.Data);
            current = current.Next;
        }

        return string.Join(" -> ", values);
    }
}
