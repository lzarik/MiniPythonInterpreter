using Grammar;

public class Assignment : Production<Assignment>, IParsableProduction
{
    public Assignment() {}

    public static Production Parse(TokenStream tokenStream)
    {
        if(tokenStream.Check(TokenType.EOF)) return null;

        Assignment assignment = new Assignment();
        Terminal variableName = tokenStream.Expect(TokenType.VARIABLE, "to initialize a new variable");
        Terminal equals = tokenStream.Expect(TokenType.ASSIGN, "to assign a value");
        Production expression = Expression.Parse(tokenStream);

        assignment.Children.Add(variableName);
        assignment.Children.Add(equals);
        assignment.Children.Add(expression);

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
