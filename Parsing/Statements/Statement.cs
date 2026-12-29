using Grammar;

public class Statement : Production<Statement>, IParsableProduction
{
    public Statement() {}

    private static Dictionary<TokenType, GetProduction> TokenToParseMethod = new Dictionary<TokenType, GetProduction>()
    {
        [TokenType.IF] = IfStatement.Parse,
        [TokenType.WHILE] = While.Parse,
    };

    public static Production Parse(ref ReadOnlySpan<Token> tokens)
    {
        Statement statement = new Statement();

        GetProduction output = TokenToParseMethod.GetValueOrDefault(tokens[FIRST_TOKEN].Definition, SimpleStatement.Parse);
        Production finalProduction = output.Invoke(ref tokens);

        if(finalProduction == null) return null;

        statement.Children.Add(finalProduction); 

        if(finalProduction.GetType().Name == "SimpleStatement")
        {
            Terminal terminal = NewLine.Parse(tokens[FIRST_TOKEN]);
            statement.Children.Add(terminal);
            tokens = tokens.Slice(1);
        }

        return statement;
    }

    public override ASTNode? ToAST()
    {
        return Children[0].ToAST();
    }
}

public class SimpleStatement : Production<SimpleStatement>, IParsableProduction
{
    public SimpleStatement()
    {
    }

    public static Production Parse(ref ReadOnlySpan<Token> tokens)
    {
        if(tokens.IsEmpty) return null;

        SimpleStatement simpleStatement = new SimpleStatement();

        GetProduction getNode = Expression.Parse;

        List<GetProduction> tryParses = new List<GetProduction>()
        {
            Expression.Parse,  
            Assignment.Parse,
        };

        foreach(GetProduction parse in tryParses)
        {
            Production output = parse.Invoke(ref tokens);

            if(output == null) continue;

            simpleStatement.Children.Add(output);

            return simpleStatement;
        }
        return null;
    }

    public override ASTNode? ToAST()
    {
        return Children[0].ToAST();
    }
}
