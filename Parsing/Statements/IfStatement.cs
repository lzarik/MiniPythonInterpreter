using Grammar;

public class IfStatement : Production<IfStatement>, IParsableProduction
{
    public IfStatement() {}

    private static Dictionary<TokenType, GetTerminal> TokenTypeToProduction = new Dictionary<TokenType, GetTerminal>()
    {
        
    };

    public static Production Parse(TokenStream tokenStream)
    {
        IfStatement ifStatement = new IfStatement(); 

        ifStatement.Children.Add(tokenStream.Expect(TokenType.IF, "to start an if statement")); 
        ifStatement.Children.Add(Expression.Parse(tokenStream));
        ifStatement.Children.Add(tokenStream.Expect(TokenType.COLON, "to end an if statement")); 
        ifStatement.Children.Add(Block.Parse(tokenStream));

        // while(tokenStream.Peek().Definition == TokenType.ELIF)
        // {
            
        // }

        return ifStatement;
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}