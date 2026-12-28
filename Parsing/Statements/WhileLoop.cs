using Grammar;

public class While : Production<While>, IParsableProduction
{
    public While()
    {
    }

    public static Production Parse(ref ReadOnlySpan<Token> tokens)
    {
        While whileProduction = new While();

        throw new NotImplementedException("Need to implement while loop");

        return whileProduction;
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}