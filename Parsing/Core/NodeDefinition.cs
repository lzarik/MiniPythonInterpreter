using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography.X509Certificates;
using System.Security.Principal;
using Grammar;

public abstract class Node
{
    public static readonly int FIRST_TOKEN = 0;

    public Node() {}

    public abstract ASTNode? ToAST();
}
public class Terminal : Node
{
    public Token Token { get; private set; }
    public Terminal(Token token)
    {
        this.Token = token;
    }

    public override string ToString()
    {
        return $"{GetType().Name}: \"{Token.Lexeme}\"";
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}

public interface IParsableTerminal
{
    static abstract Terminal Parse(Token token);
}

public interface IParsableProduction
{
    static abstract Production Parse(TokenStream tokenStream);
}

public abstract class Production<TSelf> : Production where TSelf : Production<TSelf>, IParsableProduction;

public abstract class Production : Node
{
    public List<Node> Children;
    public delegate Production GetProduction(TokenStream tokenStream);
    public delegate Terminal GetTerminal(Token token);
    
    public Production()
    {
        Children = new List<Node>();
    }

    public override string ToString()
    {
        return GetType().Name;
    }
}

public class Program : Production<Program>, IParsableProduction
{
    public Program()
    {
    }

    private static Dictionary<TokenType, GetProduction> TokenToMatchingProduction = new Dictionary<TokenType, GetProduction>()
    {
        [TokenType.DEF] = Function.Parse,
    };

    public static Production Parse(TokenStream tokenStream)
    {
        Program program = new Program();

        GetProduction parse = TokenToMatchingProduction.GetValueOrDefault(tokenStream.Peek().Definition, Statement.Parse);

        while(tokenStream.Peek().Definition != TokenType.EOF)
        {
            Production output = parse.Invoke(tokenStream);
            program.Children.Add(output);
        }
        
        Terminal eof = tokenStream.Expect(TokenType.EOF, "to mark the end of the file");
        program.Children.Add(eof);


        return program;
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}

public class EOF : Terminal, IParsableTerminal
{
    public EOF(Token token) : base(token)
    {
    }

    public static Terminal Parse(Token token)
    {
        if(token.Definition != TokenType.DEF) return null;

        EOF eof = new EOF(token);

        return eof; 
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}