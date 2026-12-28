using Grammar;

public class LeftParenthesis : Terminal, IParsableTerminal
{
    public LeftParenthesis(Token token) : base(token)
    {
    }

    public static Terminal Parse(Token token)
    {
        if(token.Definition != TokenType.LPAREN) return null;

        return new LeftParenthesis(token);
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}

public class RightParenthesis : Terminal, IParsableTerminal
{
    public RightParenthesis(Token token) : base(token)
    {
    }

    public static Terminal Parse(Token token)
    {
        if(token.Definition != TokenType.RPAREN) return null;

        return new RightParenthesis(token);
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}
