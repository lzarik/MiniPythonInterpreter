using Parsing;

public class AbstractSyntaxTree
{
    private static void PrintTree(ASTNode node, int depth = 0)
    {
        string indent = new string(' ', depth * 2);
        Console.WriteLine(indent + node);

        if(node is not ASTProduction production) return;

        foreach(ASTNode child in production.Children)
        {
            PrintTree(child, depth + 1);
        }
    }
    public static List<ASTNode> ProduceAST(Program startNode)
    {
        List<ASTNode> astNodes = new List<ASTNode>();

        foreach(Production child in startNode.Children)
        {
            ASTNode nodeToAdd = child.ToAST();

            if(nodeToAdd == null) throw new ArgumentException("Something went wrong during AST conversion");

            astNodes.Add(nodeToAdd);
        }

        foreach(ASTNode node in astNodes)
        {
            PrintTree(node);
        }

        
        return astNodes;
    }
}