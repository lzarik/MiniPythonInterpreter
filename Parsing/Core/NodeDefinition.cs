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
        List<ASTNode> programChildren = new List<ASTNode>(); 

        foreach(Node child in Children)
        {
            if(child is Terminal) continue; 
            
            ASTNode astNode = child.ToAST();
            programChildren.Add(astNode);
        }

        return new ProgramAST(programChildren); 
    }
}

public class ProgramAST : ASTProduction
{
    public ProgramAST(List<ASTNode> children)
    {
        this.Children = children; 
    }
}