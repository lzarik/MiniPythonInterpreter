using Grammar;

public class Statement : Production<Statement>, IParsableProduction
{
    public Statement() {}

    private static Dictionary<TokenType, GetProduction> TokenToParseMethod = new Dictionary<TokenType, GetProduction>()
    {
        [TokenType.IF] = IfStatement.Parse,
        [TokenType.WHILE] = While.Parse,
    };

    public static Production Parse(TokenStream tokenStream)
    {
        Statement statement = new Statement();

        GetProduction output = TokenToParseMethod.GetValueOrDefault(tokenStream.Peek().Definition, SimpleStatement.Parse);
        Production finalProduction = output.Invoke(tokenStream);

        if(finalProduction == null) return null;

        statement.Children.Add(finalProduction); 

        if(finalProduction.GetType().Name == "SimpleStatement")
        {
            Terminal terminal = NewLine.Parse(tokenStream.Peek());
            statement.Children.Add(terminal);
            tokenStream.Advance();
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

    public static Production Parse(TokenStream tokenStream)
    {
        if(tokenStream.Check(TokenType.EOF)) return null;

        SimpleStatement simpleStatement = new SimpleStatement();

        GetProduction getNode = Expression.Parse;

        List<GetProduction> tryParses = new List<GetProduction>()
        {
            Expression.Parse,  
            Assignment.Parse,
        };

        foreach(GetProduction parse in tryParses)
        {
            Production output = parse.Invoke(tokenStream);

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
