using Grammar;

public delegate Production GetNode(ref ReadOnlySpan<Token> tokens);

public class Statement : Production
{
    public Statement(Token token) : base(token)
    {
    }

    public static Production Parse(ref ReadOnlySpan<Token> tokens)
    {
        GetNode getNode = Expression.Parse;

        List<GetNode> tryParses = new List<GetNode>()
        {
            SimpleStatement.Parse,
            
        };

        foreach(GetNode parse in tryParses)
        {
            Production output = parse.Invoke(ref tokens);

            if(output == null) continue;

            return output;
        }

        return null;
    }

    public override ASTNode? ToAST()
    {
        return Children[0].ToAST();
    }
}

public class SimpleStatement : Production
{
    public SimpleStatement(Token token) : base(token)
    {
    }

    public static Production Parse(ref ReadOnlySpan<Token> tokens)
    {
        if(tokens.IsEmpty) return null;

        SimpleStatement simpleStatement = new SimpleStatement(tokens[0]);

        GetNode getNode = Expression.Parse;

        List<GetNode> tryParses = new List<GetNode>()
        {
            Assignment.Parse,
            Expression.Parse,  
            IfStatement.Parse
        };

        foreach(GetNode parse in tryParses)
        {
            Production output = parse.Invoke(ref tokens);

            if(output == null) continue;

            Terminal newLine = NewLine.Parse(tokens[0]);

            simpleStatement.Children.Add(output);
            simpleStatement.Children.Add(newLine);

            tokens = tokens.Slice(1);

            return simpleStatement;
        }
        return null;
    }

    public override ASTNode? ToAST()
    {
        return Children[0].ToAST();
    }
}
