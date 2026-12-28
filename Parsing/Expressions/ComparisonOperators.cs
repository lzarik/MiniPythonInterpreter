using Grammar;

public class EqualsEquals : Production
{
    public EqualsEquals(Token token) : base(token)
    {
    }

    public static Production Parse(Token token)
    {
        if(token.Definition != TokenType.EQUALSEQUALS) return null;

        EqualsEquals equalsEquals = new EqualsEquals(token);
        equalsEquals.Children.Add(EqualsEqualsSymbol.Parse(token));

        return equalsEquals;
    }

    public override ASTNode? ToAST()
    {
        return Children[0].ToAST();
    }
}

public class EqualsEqualsSymbol : Terminal, IParsableTerminal
{
    public EqualsEqualsSymbol(string symbol) : base(symbol) {} 

    public static Terminal Parse(Token token)
    {
        if(token.Definition != TokenType.EQUALSEQUALS) return null; 

        return new EqualsEqualsSymbol(token.Lexeme);
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}
