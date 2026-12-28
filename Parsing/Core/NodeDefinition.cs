using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography.X509Certificates;
using System.Security.Principal;
using Grammar;

public abstract class Node
{
    public Node() {}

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

public interface IParsableTerminal
{
    static abstract Terminal Parse(Token token);
}

public abstract class Production : Node
{
    public Token Token { get; private set; }
    public List<Node> Children;
    public delegate Production GetNode(ref ReadOnlySpan<Token> tokens);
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

public class Program : Production
{
    public Program(Token token) : base(token) 
    {
    }

    private static Dictionary<TokenType, GetNode> TokenToMatchingProduction = new Dictionary<TokenType, GetNode>()
    {
        [TokenType.DEF] = Function.Parse,
    };

    public static Production Parse(ReadOnlySpan<Token> tokens)
    {
        GetNode parse = TokenToMatchingProduction.GetValueOrDefault(tokens[0].Definition, Statement.Parse);

        return parse.Invoke(ref tokens);
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}