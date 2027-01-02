public class ASTInt : ASTTerminal
{
    public int Number;

    public ASTInt(int number)
    {
        this.Number = number;
    }
}


// public class Assign : ASTNode
// {
//     Var target; 
//     List<ASTNode> Children;

//     public Assign()
//     {
        
//     }
// }

public class PlusAST : ASTProduction 
{
    public string OperationSymbol = "+";

    public PlusAST()
    {
    }
}