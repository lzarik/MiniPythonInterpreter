using Grammar;

public class Integer : Terminal, IParsableTerminal
{
    public Integer(Token token) : base(token) {} 

    public static Terminal Parse(Token token)
    {
        if(token.Definition != TokenType.NUMBER) return null; 

        return new Integer(token);
    }

    public override ASTNode? ToAST()
    {
        return new Int(int.Parse(Token.Lexeme));
    }
}

public class Variable : Terminal, IParsableTerminal
{
    public Variable(Token token) : base(token)
    {
    }

    public static Terminal Parse(Token token)
    {
        if(token.Definition != TokenType.VARIABLE) return null; 

        return new Variable(token);
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}
