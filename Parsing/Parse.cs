using Grammar;
using Parsing;

public class Parse
{
    public static void ParseTokens(List<Token> tokens)
    {
        Program CSTHead = ConcreteSyntaxTree.BuildCST(tokens); 
        //AbstractSyntaxTree.ProduceAST(CSTHead);
    }
}