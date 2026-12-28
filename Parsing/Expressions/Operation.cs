using Grammar;

public class Operation : Production
{
    public Operation(Token token) : base(token)
    {
    }

    public static Production Parse(Token token)
    {
        Operation operation = new Operation(token); 

        List<Func<Token, Production>> funcs = new List<Func<Token, Production>>()
        {
          Plus.Parse,
          Minus.Parse,
          Multiply.Parse,
          Divide.Parse,
          EqualsEquals.Parse,
        };

        foreach(Func<Token, Production> function in funcs)
        {
            Production result = function.Invoke(token);

            if(result == null) continue;

            operation.Children.Add(result);

            return operation;
        }

        return null; 
    }

    public override ASTNode? ToAST()
    {
        return Children[0].ToAST();
    }
}
