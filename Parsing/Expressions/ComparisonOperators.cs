using Grammar;

public class IsEqual : Production<IsEqual>, IParsableProduction
{
    public IsEqual()
    {
    }

    public static Production Parse(TokenStream tokenStream)
    {
        IsEqual equalsEquals = new IsEqual();
        equalsEquals.Children.Add(tokenStream.Expect(TokenType.EQUALSEQUALS, "to make an equality comparison"));

        return equalsEquals;
    }

    public override ASTNode? ToAST()
    {
        return Children[0].ToAST();
    }
}
