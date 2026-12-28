using System.Security.Cryptography.X509Certificates;
using System.Security.Principal;
using System.Runtime.InteropServices;
using Grammar;
using Microsoft.VisualBasic;

namespace Parsing;

public class ReturnValue
{
    public Terminal? Node; 
};

public class ConcreteSyntaxTree
{
    private static void PrintTree(Node node, int depth = 0)
    {
        string indent = new string(' ', depth * 2);
        Console.WriteLine(indent + node);

        if(node is not Production production) return;

        foreach(Node child in production.Children)
        {
            PrintTree(child, depth + 1);
        }
    }

    public static Program BuildCST(List<Token> tokens)
    {
        ReadOnlySpan<Token> remaining = CollectionsMarshal.AsSpan(tokens);
        Program program = new Program();

        while(remaining.Length != 0)
        {
            Production production = Program.Parse(ref remaining);

            if(production == null) throw new ArgumentException($"Could not parse a statement at: {remaining[0]}");

            program.Children.Add(production);
            
        }

        foreach(Production node in program.Children)
        {
            PrintTree(node);
        }
        return program; 
    }
}
