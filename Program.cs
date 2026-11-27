using System;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;

int[] values = [42, 18, 65, 9, 27, 55, 90, 33];
int compareCount = 0;

Node? root = null;
foreach (int value in values)
{
    root = Insert(root, value);
}

Console.WriteLine($"Вузлів у дереві: {CountNodes(root)}");

Console.Write("Симетричний обхід:");
Inorder(root);
Console.WriteLine();

compareCount = 0;
bool found55 = Search(root, 55, ref compareCount);
Console.WriteLine($"search(root, 55) = {found55}, порівнянь = {compareCount}");

compareCount = 0;
bool found30 = Search(root, 30, ref compareCount);
Console.WriteLine($"search(root, 30) = {found30}, порівнянь = {compareCount}");

root = Insert(root, 27);
Console.WriteLine($"Вузлів після повторної вставки 27: {CountNodes(root)}");

Node Insert(Node? node, int key)
{
    if (node is null)
        return new Node(key);

    if (key < node.Value)
        node.Left = Insert(node.Left, key);
    else if (key > node.Value)
        node.Right = Insert(node.Right, key);

    return node;
}

bool Search(Node? node, int key, ref int comparisons)
{
    if (node is null)
        return false;

    comparisons++;
    if (key == node.Value)
        return true;

    return key < node.Value
        ? Search(node.Left, key, ref comparisons)
        : Search(node.Right, key, ref comparisons);
}

void Inorder(Node? node)
{
    if (node is null)
        return;

    Inorder(node.Left);
    Console.Write($" {node.Value}");
    Inorder(node.Right);
}

int CountNodes(Node? node)
{
    if (node is null)
        return 0;

    return 1 + CountNodes(node.Left) + CountNodes(node.Right);
}

class Node(int value)
{
    public int Value { get; } = value;
    public Node? Left { get; set; }
    public Node? Right { get; set; }
}
