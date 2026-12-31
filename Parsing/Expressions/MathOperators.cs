using Grammar;

public class Plus : Production<Plus>, IParsableProduction
{
    public Plus()
    {
    }

    public static Production Parse(TokenStream tokeStream)
    {
        Plus plus = new Plus();
        plus.Children.Add(tokeStream.Expect(TokenType.ADD, "to make an addition statement"));

        return plus;
    }

    public override ASTNode? ToAST()
    {
        return Children[0].ToAST();
    }
}



public class Minus : Production<Minus>, IParsableProduction
{
    public Minus() 
    {
    }

    public static Production Parse(TokenStream tokenStream)
    {
        Minus subtract = new Minus();
        subtract.Children.Add(tokenStream.Expect(TokenType.SUBTRACT, "to make a subtraction statement"));


        return subtract;
    }

    public override ASTNode? ToAST()
    {
        return Children[0].ToAST();
    }
}

public class Multiply : Production<Multiply>, IParsableProduction
{
    public Multiply()
    {
    }

    public static Production Parse(TokenStream tokenStream)
    {
        Multiply multiply = new Multiply();
        multiply.Children.Add(tokenStream.Expect(TokenType.MULTIPLY, "to make a multiplication statement"));

        return multiply;
    }

    public override ASTNode? ToAST()
    {
        return Children[0].ToAST();
    }
}



public class Divide : Production
{
    public Divide()
    {
    }

    public static Production Parse(TokenStream tokenStream)
    {
        Divide divide = new Divide();
        divide.Children.Add(tokenStream.Expect(TokenType.DIVIDE, "to make a division statement"));

        return divide;
    }

    public override ASTNode? ToAST()
    {
        return Children[0].ToAST();
    }
}
