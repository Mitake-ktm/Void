using System;

public class Node
{
    public Guid Id { get; set; }
    public string Text { get; set; }

    public Node(string text)
    {
        Id = Guid.NewGuid();
        Text = text;
    }

    public override string ToString()
    {
        return Text;
    }
}
