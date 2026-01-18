namespace DSA.CSharp.Trees;

public class BinarySearchTree<T> where T : IComparable<T>
{
    private class Node
    {
        public T Data;
        public Node? Left;
        public Node? Right;

        public Node(T data)
        {
            Data = data;
            Left = Right = null;
        }
    }

    private Node? root;
    private int count;

    public int Count => count;

    // Insert
    public void Insert(T data)
    {
        root = InsertRecursive(root, data);
        count++;
    }

    private Node InsertRecursive(Node? node, T data)
    {
        if (node == null)
            return new Node(data);

        if (data.CompareTo(node.Data) < 0)
            node.Left = InsertRecursive(node.Left, data);
        else
            node.Right = InsertRecursive(node.Right, data);

        return node;
    }

    // Search
    public bool Contains(T data)
    {
        return ContainsRecursive(root, data);
    }

    private bool ContainsRecursive(Node? node, T data)
    {
        if (node == null) return false;

        int cmp = data.CompareTo(node.Data);

        if (cmp == 0) return true;
        if (cmp < 0) return ContainsRecursive(node.Left, data);
        return ContainsRecursive(node.Right, data);
    }

    // InOrder Traversal (sorted)
    public List<T> InOrder()
    {
        List<T> result = new();
        InOrderRecursive(root, result);
        return result;
    }

    private void InOrderRecursive(Node? node, List<T> result)
    {
        if (node == null) return;

        InOrderRecursive(node.Left, result);
        result.Add(node.Data);
        InOrderRecursive(node.Right, result);
    }

    // Find minimum
    public T Min()
    {
        if (root == null)
            throw new InvalidOperationException("Tree is empty.");

        Node current = root;
        while (current.Left != null)
            current = current.Left;

        return current.Data;
    }

    // Find maximum
    public T Max()
    {
        if (root == null)
            throw new InvalidOperationException("Tree is empty.");

        Node current = root;
        while (current.Right != null)
            current = current.Right;

        return current.Data;
    }
}
