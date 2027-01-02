using System.Net.Http.Headers;
using Grammar;

public class ASTVariable : ASTTerminal
{
    public string VariableSymbol = string.Empty;

    public ASTVariable(string VariableSymbol)
    {
        this.VariableSymbol = VariableSymbol;
    }
}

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
        Terminal variableChild = (Terminal)Children[FIRST_TOKEN];
        return new ASTVariable(variableChild.Token.Lexeme);
    }
}