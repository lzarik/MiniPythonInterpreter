using Grammar;

public class Function : Production<Function>, IParsableProduction
{
    public Function() {}

    public static Production Parse(TokenStream tokenStream)
    {
        if(tokenStream.Check(TokenType.EOF)) return null;

        throw new NotImplementedException("You still need to implement functions");
        Function function = new Function();

        return function; 
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}

public class DefSymbol : Terminal
{
    public DefSymbol(Token token) : base(token)
    {
    }

    public static Terminal Parse(Token token)
    {
        if(token.Definition != TokenType.DEF) return null;

        DefSymbol def = new DefSymbol(token);
        return def;
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}