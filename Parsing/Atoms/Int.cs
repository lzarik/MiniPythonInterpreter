using System.Net.Http.Headers;
using Grammar;

public class Int : Production<Int>, IParsableProduction
{
    public static Production Parse(TokenStream tokenStream)
    {
        Int intProduction = new Int(); 

        intProduction.Children.Add(tokenStream.Expect(TokenType.NUMBER, "for an integer"));

        return intProduction; 
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}