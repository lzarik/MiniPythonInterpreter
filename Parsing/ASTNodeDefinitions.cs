// Base class for every AST node. CST nodes return one of these from ToAST().
public abstract class ASTNode
{
    
}

public abstract class ASTTerminal : ASTNode
{
}

public abstract class ASTProduction : ASTNode
{
    public List<ASTNode> Children = new List<ASTNode>();
}
