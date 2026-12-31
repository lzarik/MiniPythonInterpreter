using System.Net.Http.Headers;
using Grammar;

public class Variable : Production<Variable>, IParsableProduction
{
    public static Production Parse(TokenStream tokenStream)
    {
        Variable variable = new Variable();

        variable.Children.Add(tokenStream.Expect(TokenType.VARIABLE, "to make a variable"));

        return variable; 
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}