using System.Security.Cryptography.X509Certificates;
using System.Security.Principal;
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
        TokenStream tokenStream = new TokenStream(tokens);
        Program program = new Program();

        while(!tokenStream.Check(TokenType.EOF))
        {
            Production production = Program.Parse(tokenStream);

            if(production == null) throw new ArgumentException($"Could not parse a statement at: {tokenStream.Peek()}");

            program.Children.Add(production);
            
        }

        foreach(Production node in program.Children)
        {
            PrintTree(node);
        }
        return program; 
    }
}
