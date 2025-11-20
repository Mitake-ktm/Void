using System.Collections.Generic;

public class VoidSpace
{
    public List<Node> Nodes { get; set; }
    public List<Link> Links { get; set; }

    public VoidSpace()
    {
        Nodes = new List<Node>();
        Links = new List<Link>();
    }

    public Node AddNode(string text)
    {
        var node = new Node(text);
        Nodes.Add(node);
        return node;
    }

    public Link AddLink(Guid from, Guid to)
    {
        var link = new Link(from, to);
        Links.Add(link);
        return link;
    }

    public Node? FindNode(Guid id)
    {
        return Nodes.Find(n => n.Id == id);
    }
}
