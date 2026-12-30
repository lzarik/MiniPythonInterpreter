using Grammar;

public class Assignment : Production<Assignment>, IParsableProduction
{
    public Assignment() {}

    public static Production Parse(TokenStream tokenStream)
    {
        if(tokenStream.Check(TokenType.EOF)) return null;

        Assignment assignment = new Assignment();
        Terminal variableName = Variable.Parse(tokenStream.Peek());

        if(variableName == null) return null;

        tokenStream.Advance();

        //while(!tokenStream.Check(TokenType.EOF) && tokenStream.Check(TokenType.WHITESPACE)) tokenStream.Advance();

        Terminal? equals = tokenStream.Check(TokenType.EOF) ? null : AssignSymbol.Parse(tokenStream.Peek());

        if(equals == null) return null;

        tokenStream.Advance();

        //while(!tokenStream.Check(TokenType.EOF) && tokenStream.Check(TokenType.WHITESPACE)) tokenStream.Advance();

        Production value = Expression.Parse(tokenStream);

        if(value == null) return null;

        assignment.Children.Add(variableName);
        assignment.Children.Add(equals);
        assignment.Children.Add(value);

        return assignment;
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}

public class AssignSymbol : Terminal, IParsableTerminal
{
    public AssignSymbol(Token token) : base(token) {} 

    public static Terminal Parse(Token token)
    {
        if(token.Definition != TokenType.ASSIGN) return null; 

        return new AssignSymbol(token);
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}
