using System;

internal class Program
{
    static void Main(string[] args)
    {
        var voidSpace = new VoidSpace();

        Console.WriteLine("=== Void Console ===");
        Console.WriteLine("Type a word or phrase to create a Node.");
        Console.WriteLine("Commands :");
        Console.WriteLine("  /list      : Nodes list");
        Console.WriteLine("  /link      : creates a link between two nodes");
        Console.WriteLine("  /quit      : quit");
        Console.WriteLine();

        while (true)
        {
            Console.Write("> ");
            var input = Console.ReadLine()?.Trim();

            if (string.IsNullOrWhiteSpace(input))
                continue;

            if (input == "/quit")
                break;

            if (input == "/list")
            {
                if (voidSpace.Nodes.Count == 0)
                {
                    Console.WriteLine("Aucun node dans le vide.");
                }
                else
                {
                    Console.WriteLine("Nodes existants :");
                    foreach (var n in voidSpace.Nodes)
                    {
                        Console.WriteLine($"  {n.Id}  =>  \"{n.Text}\"");
                    }
                }
                continue;
            }

            if (input == "/link")
            {
                Console.Write("ID du premier node : ");
                var id1Str = Console.ReadLine();

                Console.Write("ID du second node : ");
                var id2Str = Console.ReadLine();

                if (Guid.TryParse(id1Str, out Guid id1) &&
                    Guid.TryParse(id2Str, out Guid id2))
                {
                    voidSpace.AddLink(id1, id2);
                    Console.WriteLine("Lien créé !");
                }
                else
                {
                    Console.WriteLine("IDs invalides.");
                }
                continue;
            }

            var node = voidSpace.AddNode(input);
            Console.WriteLine($"Node créé : {node.Id}");
        }

        Console.WriteLine("Fin du programme.");
    }
}
