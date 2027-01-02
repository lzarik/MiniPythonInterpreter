using Grammar;

public class Assignment : Production<Assignment>, IParsableProduction
{
    public Assignment() {}

    public static Production Parse(TokenStream tokenStream)
    {
        if(tokenStream.Check(TokenType.EOF)) return null;

        Assignment assignment = new Assignment();
        Production variableName = Variable.Parse(tokenStream); 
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

        ASTVariable astVariable = (ASTVariable)Children[0].ToAST();
        assignmentChildren.Add(this.Children[2].ToAST());
        AssignmentAST assignmentAST = new AssignmentAST(assignmentChildren, astVariable.VariableSymbol);

        return assignmentAST; 
    }
}

public class AssignmentAST : ASTProduction
{
    public string VariableToAssign = string.Empty; 
    public AssignmentAST(List<ASTNode> children, string variableName)
    {
        this.VariableToAssign = variableName; 
        this.Children = children; 
    }
}
