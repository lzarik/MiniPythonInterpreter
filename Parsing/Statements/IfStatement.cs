using Grammar;

public class IfStatement : Production<IfStatement>, IParsableProduction
{
    public IfStatement() {}

    public static Production Parse(ref ReadOnlySpan<Token> tokens)
    {
        ReadOnlySpan<Token> rest = tokens;
        IfStatement ifStatement = new IfStatement(); 

        while(!tokens.IsEmpty && tokens[0].Definition != TokenType.COLON)
        {
            
        }

        

        Terminal ifTerminal = If.Parse(rest[0]);

        if(ifTerminal == null) return null;

        rest = rest.Slice(1);

        while(!rest.IsEmpty && rest[0].Definition == TokenType.WHITESPACE) rest = rest.Slice(1);

        Production expression = Expression.Parse(ref rest);

        if(expression == null) return null;

        Terminal? colon = rest.IsEmpty ? null : Colon.Parse(rest[0]);

        if(colon == null) return null;

        rest = rest.Slice(1);

        Production block = Block.Parse(ref rest);

        if(block == null) return null;

        ifStatement.Children.Add(ifTerminal);
        ifStatement.Children.Add(expression);
        ifStatement.Children.Add(colon);
        ifStatement.Children.Add(block);

        tokens = rest;
        return ifStatement;
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}

public class If : Terminal, IParsableTerminal
{
    public If(Token token) : base(token)
    {
    }

    public static Terminal Parse(Token token)
    {
        if(token.Definition != TokenType.IF) return null;

        return new If(token);
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}

public class Colon : Terminal, IParsableTerminal
{
    public Colon(Token token) : base(token)
    {
    }

    public static Terminal Parse(Token token)
    {
        if(token.Definition != TokenType.COLON) return null;

        return new Colon(token);
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}
