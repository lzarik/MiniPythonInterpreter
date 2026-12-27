using Grammar;

public class Plus : Production
{
    public Plus(Token token) : base(token)
    {
    }

    public static Production Parse(Token token)
    {
        if(token.Definition != TokenType.ADD) return null;

        Plus plus = new Plus(token);
        plus.Children.Add(PlusSymbol.Parse(token));

        return plus;
    }

    public override ASTNode? ToAST()
    {
        return Children[0].ToAST();
    }
}

public class Minus : Production
{
    public Minus(Token token) : base(token)
    {
    }

    public static Production Parse(Token token)
    {
        if(token.Definition != TokenType.SUBTRACT) return null;

        Minus minus = new Minus(token);
        minus.Children.Add(MinusSymbol.Parse(token));

        return minus;
    }

    public override ASTNode? ToAST()
    {
        return Children[0].ToAST();
    }
}

public class Multiply : Production
{
    public Multiply(Token token) : base(token)
    {
    }

    public static Production Parse(Token token)
    {
        if(token.Definition != TokenType.MULTIPLY) return null;

        Multiply multiply = new Multiply(token);
        multiply.Children.Add(MultiplySymbol.Parse(token));

        return multiply;
    }

    public override ASTNode? ToAST()
    {
        return Children[0].ToAST();
    }
}

public class Divide : Production
{
    public Divide(Token token) : base(token)
    {
    }

    public static Production Parse(Token token)
    {
        if(token.Definition != TokenType.DIVIDE) return null;

        Divide divide = new Divide(token);
        divide.Children.Add(DivideSymbol.Parse(token));

        return divide;
    }

    public override ASTNode? ToAST()
    {
        return Children[0].ToAST();
    }
}

public class Term : Production
{
    public Term(Token token) : base(token)
    {
    }

    public static Production Parse(Token token)
    {
        Term term = new Term(token);

        List<Func<Token, Terminal>> funcs = new List<Func<Token, Terminal>>()
        {
          Variable.Parse,
          Integer.Parse,
        };

        foreach(Func<Token, Terminal> function in funcs)
        {
            Terminal result = function.Invoke(token);

            if(result == null) continue;

            term.Children.Add(result);

            return term;
        }

        return null; 
    }

    public override ASTNode? ToAST()
    {
        return Children[0].ToAST();
    }
}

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

public delegate Production GetNode(ref ReadOnlySpan<Token> tokens);

public class Expression : Production
{
    public Expression(Token token) : base(token)
    {
    }

    private static Dictionary<TokenType, int> BindingPowers = new Dictionary<TokenType, int>()
    {
        [TokenType.ADD] = 10,
        [TokenType.SUBTRACT] = 10,
        [TokenType.MULTIPLY] = 20,
        [TokenType.DIVIDE] = 20,
    };

    public static Production Parse(ref ReadOnlySpan<Token> tokens)
    {
        Expression expression = new Expression(tokens[0]);
        Production firstTerm = Term.Parse(tokens[0]);
        
        tokens = tokens.Slice(1);
        expression.Children.Add(firstTerm);

        if(tokens.IsEmpty) return expression;

        while(tokens[0].Definition == TokenType.WHITESPACE) tokens = tokens.Slice(1);
   
        Production op = Operation.Parse(tokens[0]);
        tokens = tokens.Slice(1);

        while(tokens[0].Definition == TokenType.WHITESPACE) tokens = tokens.Slice(1);
        
        Production secondTerm = Parse(ref tokens);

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

                return secondTerm; 
            }
        }

        
        expression.Children.Add(op);
        expression.Children.Add(secondTerm);
        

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

public class Assignment : Production
{
    public Assignment(Token token) : base(token) {}

    public static Production Parse(ReadOnlySpan<Token> tokens)
    {
        Terminal variableName = Variable.Parse(tokens[0]);

        if(variableName == null) return null;

        Assignment assignment = new Assignment(tokens[0]);
        tokens = tokens.Slice(1);

        return assignment;
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}

public class Statement : Production
{
    public Statement(Token token) : base(token)
    {
    }

    public static Production Parse(ref ReadOnlySpan<Token> tokens)
    {
        GetNode getNode = Expression.Parse;

        List<GetNode> tryParses = new List<GetNode>()
        {
            Expression.Parse,
        };

        foreach(GetNode parse in tryParses)
        {
            Production output = parse.Invoke(ref tokens);

            if(output == null) continue;

            return output;
        }

        return null;
    }

    public override ASTNode? ToAST()
    {
        return Children[0].ToAST();
    }
}