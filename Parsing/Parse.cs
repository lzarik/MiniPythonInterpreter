using Grammar;
using Parsing;

public class Parse
{
    public static void ParseTokens(List<Token> tokens)
    {
        AbstractSyntaxTree.ProduceAST(ConcreteSyntaxTree.BuildCST(tokens));
    }
}