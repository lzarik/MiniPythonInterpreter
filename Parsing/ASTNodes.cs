public class Int : ASTTerminal
{
    public int Number;

    public Int(int number)
    {
        this.Number = number;
    }
}

public class Var : ASTTerminal
{
    public string VariableSymbol;

    public Var(string VariableSymbol)
    {
        this.VariableSymbol = VariableSymbol;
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