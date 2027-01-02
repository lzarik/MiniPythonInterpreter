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

        return ifStatement;
    }

    public override ASTNode? ToAST()
    {
        ASTNode condition = Children[1].ToAST();
        Production block = (Production)Children[3];
        List<ASTNode> bodyChildren = new List<ASTNode>(); 

        foreach(Node child in block.Children)
        {
            if(child is Terminal) continue; 
            
            bodyChildren.Add(child.ToAST());
        }

        return new IfStatementAST(condition, bodyChildren);
    }
}

public class Condition : ASTProduction
{
    ASTNode Expression; 

    public Condition(ASTNode expression)
    {
        this.Expression = expression; 
    }
}

public class Body : ASTProduction
{
    public Body(List<ASTNode> nodes)
    {
        this.Children = nodes;
    }
}

public class IfStatementAST : ASTProduction
{
    ASTNode Condition;
    Body Body;

    public IfStatementAST(ASTNode condition, List<ASTNode> nodes)
    {
        Condition = condition; 
        Body = new Body(nodes); 
    }
}