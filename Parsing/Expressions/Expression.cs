using Grammar;

public class Expression : Production
{
    public Expression(Token token) : base(token)
    {
    }

    private static Dictionary<TokenType, int> BindingPowers = new Dictionary<TokenType, int>()
    {
        [TokenType.EQUALSEQUALS] = 5,
        [TokenType.ADD] = 10,
        [TokenType.SUBTRACT] = 10,
        [TokenType.MULTIPLY] = 20,
        [TokenType.DIVIDE] = 20,
    };

    public static Production Parse(ref ReadOnlySpan<Token> tokens)
    {
        if(tokens.IsEmpty) return null;

        ReadOnlySpan<Token> rest = tokens; // working copy: tokens only moves when we succeed

        Expression expression = new Expression(rest[0]);
        Production firstTerm = Term.Parse(rest[0]);

        if(firstTerm == null) return null;
        
        rest = rest.Slice(1);
        expression.Children.Add(firstTerm);

        while(!rest.IsEmpty && rest[0].Definition == TokenType.WHITESPACE) rest = rest.Slice(1);

        if(rest.IsEmpty)
        {
            tokens = rest;
            return expression;
        }
   
        Production op = Operation.Parse(rest[0]);

        if(op == null) // not an operator, so leave it for the caller
        {
            tokens = rest;
            return expression;
        }

        rest = rest.Slice(1);

        while(!rest.IsEmpty && rest[0].Definition == TokenType.WHITESPACE) rest = rest.Slice(1);
        
        Production secondTerm = Parse(ref rest);

        if(secondTerm == null) return null;

        if(secondTerm.Children.Count > 1 && secondTerm.Children[1] is Production operatorToScan)
        {
            if(operatorToScan.Children[0] is not Production operatorTerminal) throw new ArgumentException("Error in parsing the operator");

            if(BindingPowers[operatorTerminal.Token.Definition] < BindingPowers[op.Token.Definition])
            {
                expression.Children.Add(op);
                expression.Children.Add(secondTerm.Children[0]);
                
                Node term = secondTerm.Children[2];
                Node lowerBindedOp = secondTerm.Children[1];

                secondTerm.Children.Clear();
                secondTerm.Children.Add(term);
                secondTerm.Children.Add(lowerBindedOp);
                secondTerm.Children.Add(expression);

                tokens = rest;
                return secondTerm; 
            }
        }

        
        expression.Children.Add(op);
        expression.Children.Add(secondTerm);

        tokens = rest;
        return expression;
    }

    public override ASTNode? ToAST()
    {
        if(Children.Count == 1)
        {
            return Children[0].ToAST();
        }
        else
        {
            // hard coding this part 

            ASTNode firstTerm = Children[0].ToAST();
            ASTNode secondTerm = Children[2].ToAST();

            PlusAST operation = (PlusAST)Children[1].ToAST();
            operation.Children.Add(firstTerm);
            operation.Children.Add(secondTerm);

            return operation;
        }
    }
}
