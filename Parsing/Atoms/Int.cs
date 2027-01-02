using System.Globalization;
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
        Terminal child = (Terminal)Children[0];
        return new IntAST(int.Parse(child.Token.Lexeme));
    }
}

public class IntAST : ASTTerminal
{
    public int Value = 0;

    public IntAST(int value)
    {
        this.Value = value;
    }
}