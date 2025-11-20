using System;

public class Link
{
    public Guid From { get; set; }
    public Guid To { get; set; }

    public Link(Guid from, Guid to)
    {
        From = from;
        To = to;
    }
}
