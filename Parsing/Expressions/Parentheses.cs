using Grammar;

public class LeftParenthesis : Terminal, IParsableTerminal
{
    public LeftParenthesis(string symbol) : base(symbol)
    {
    }

    public static Terminal Parse(Token token)
    {
        if(token.Definition != TokenType.LPAREN) return null;

        return new LeftParenthesis(token.Lexeme);
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}

public class RightParenthesis : Terminal, IParsableTerminal
{
    public RightParenthesis(string symbol) : base(symbol)
    {
    }

    public static Terminal Parse(Token token)
    {
        if(token.Definition != TokenType.RPAREN) return null;

        return new RightParenthesis(token.Lexeme);
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}
