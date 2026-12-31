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
            Terminal terminal = tokenStream.Expect(TokenType.NEWLINE, "to end a simple statement");
            statement.Children.Add(terminal);
        }

        return statement;
    }

    public override ASTNode? ToAST()
    {
        List<ASTNode> astChildren = new List<ASTNode>();

        foreach(Node child in Children)
        {
            if(child is Terminal terminalChild)
            {
                if(terminalChild.Token.Definition == TokenType.NEWLINE) continue; 
            }

            astChildren.Add(child.ToAST());

        }
        return new ASTStatement(astChildren);
    }
}

public class ASTStatement : ASTProduction
{
    public ASTStatement(List<ASTNode> children) => this.Children = children; 
}

public class SimpleStatement : Production<SimpleStatement>, IParsableProduction
{
    public SimpleStatement()
    {
    }

    private static Dictionary<TokenType, GetProduction> TokenTypeToProduction = new Dictionary<TokenType, GetProduction>()
    {
        [TokenType.NUMBER] = Expression.Parse,
        [TokenType.VARIABLE] = Assignment.Parse,
    };

    public static Production Parse(TokenStream tokenStream)
    {
        if(tokenStream.Check(TokenType.EOF)) return null;

        SimpleStatement simpleStatement = new SimpleStatement();

        Production simpleStatementChild = TokenTypeToProduction[tokenStream.Peek().Definition].Invoke(tokenStream);
        simpleStatement.Children.Add(simpleStatementChild);

        return simpleStatement;
    }

    public override ASTNode? ToAST()
    {
        return Children[0].ToAST();
    }
}
