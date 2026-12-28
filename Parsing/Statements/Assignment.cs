using Grammar;

public class Assignment : Production<Assignment>, IParsableProduction
{
    public Assignment() {}

    public static Production Parse(ref ReadOnlySpan<Token> tokens)
    {
        if(tokens.IsEmpty) return null;

        ReadOnlySpan<Token> rest = tokens; // working copy: tokens only moves when we succeed

        Assignment assignment = new Assignment();
        Terminal variableName = Variable.Parse(rest[0]);

        if(variableName == null) return null;

        rest = rest.Slice(1);

        while(!rest.IsEmpty && rest[0].Definition == TokenType.WHITESPACE) rest = rest.Slice(1);

        Terminal? equals = rest.IsEmpty ? null : AssignSymbol.Parse(rest[0]);

        if(equals == null) return null;

        rest = rest.Slice(1);

        while(!rest.IsEmpty && rest[0].Definition == TokenType.WHITESPACE) rest = rest.Slice(1);

        Production value = Expression.Parse(ref rest);

        if(value == null) return null;

        assignment.Children.Add(variableName);
        assignment.Children.Add(equals);
        assignment.Children.Add(value);

        tokens = rest;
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
