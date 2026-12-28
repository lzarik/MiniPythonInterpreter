using Grammar;
using Parsing;

public class Parse
{
    public static void ParseTokens(List<Token> tokens)
    {
        ConcreteSyntaxTree.BuildCST(tokens);
        //AbstractSyntaxTree.ProduceAST();
    }
}