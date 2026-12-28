using Grammar;

public class IsEqual : Production
{
    public IsEqual()
    {
    }

    public static Production Parse(Token token)
    {
        if(token.Definition != TokenType.EQUALSEQUALS) return null;

        IsEqual equalsEquals = new IsEqual();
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
    public EqualsEqualsSymbol(Token token) : base(token) {} 

    public static Terminal Parse(Token token)
    {
        if(token.Definition != TokenType.EQUALSEQUALS) return null; 

        return new EqualsEqualsSymbol(token);
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}
