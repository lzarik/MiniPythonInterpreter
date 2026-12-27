using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography.X509Certificates;
using System.Security.Principal;
using Grammar;

public abstract class Node
{
    public Node() {}

    // Every CST node must say what AST node it becomes (null = dropped, e.g. whitespace).
    public abstract ASTNode? ToAST();
}
public abstract class Terminal : Node
{
    public string Symbol { get; private set; }
    public Terminal(string symbol)
    {
        this.Symbol = symbol;
    }

    public override string ToString()
    {
        return $"{GetType().Name}: \"{Symbol}\"";
    }
}

// Every terminal implements this so the compiler enforces a static Parse method.
public interface IParsableTerminal
{
    static abstract Terminal Parse(Token token);
}

public abstract class Production : Node
{
    public Token Token { get; private set; }
    public List<Node> Children;
    public Production(Token token)
    {
        Token = token;
        Children = new List<Node>();
    }

    public override string ToString()
    {
        return GetType().Name;
    }
}

public class Program
{
    public List<Production> Children;
    public Program()
    {
        Children = new List<Production>();
    }

    public static Production Parse(ReadOnlySpan<Token> tokens)
    {
        return Statement.Parse(ref tokens);
    }
}