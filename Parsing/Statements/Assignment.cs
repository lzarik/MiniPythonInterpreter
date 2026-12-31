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
        List<ASTNode> assignmentChildren = new List<ASTNode>(); 

        assignmentChildren.Add(this.Children[0].ToAST());
        assignmentChildren.Add(this.Children[2].ToAST());
        AssignmentAST assignmentAST = new AssignmentAST(assignmentChildren);

        return assignmentAST; 
    }
}

public class AssignmentAST : ASTProduction
{
    public AssignmentAST(List<ASTNode> children)
    {
        this.Children = children; 
    }
}
