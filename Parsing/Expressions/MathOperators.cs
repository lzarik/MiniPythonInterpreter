using Grammar;

public class Plus : Production
{
    public Plus()
    {
    }

    public static Production Parse(Token token)
    {
        if(token.Definition != TokenType.ADD) return null;

        Plus plus = new Plus();
        plus.Children.Add(PlusSymbol.Parse(token));

        return plus;
    }

    public override ASTNode? ToAST()
    {
        return Children[0].ToAST();
    }
}

public class PlusSymbol : Terminal, IParsableTerminal
{
    public PlusSymbol(Token token) : base(token) {} 

    public static Terminal Parse(Token token)
    {
        if(token.Definition != TokenType.ADD) return null; 

        return new PlusSymbol(token);
    }

    public override ASTNode? ToAST()
    {
        return new PlusAST();
    }
}

public class Minus : Production
{
    public Minus() 
    {
    }

    public static Production Parse(Token token)
    {
        if(token.Definition != TokenType.SUBTRACT) return null;

        Minus minus = new Minus();
        minus.Children.Add(MinusSymbol.Parse(token));

        return minus;
    }

    public override ASTNode? ToAST()
    {
        return Children[0].ToAST();
    }
}

public class MinusSymbol : Terminal, IParsableTerminal
{
    public MinusSymbol(Token token) : base(token) {} 

    public static Terminal Parse(Token token)
    {
        if(token.Definition != TokenType.SUBTRACT) return null; 

        return new MinusSymbol(token);
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}

public class Multiply : Production
{
    public Multiply()
    {
    }

    public static Production Parse(Token token)
    {
        if(token.Definition != TokenType.MULTIPLY) return null;

        Multiply multiply = new Multiply();
        multiply.Children.Add(MultiplySymbol.Parse(token));

        return multiply;
    }

    public override ASTNode? ToAST()
    {
        return Children[0].ToAST();
    }
}

public class MultiplySymbol : Terminal, IParsableTerminal
{
    public MultiplySymbol(Token token) : base(token) {} 

    public static Terminal Parse(Token token)
    {
        if(token.Definition != TokenType.MULTIPLY) return null; 

        return new MultiplySymbol(token);
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}

public class Divide : Production
{
    public Divide()
    {
    }

    public static Production Parse(Token token)
    {
        if(token.Definition != TokenType.DIVIDE) return null;

        Divide divide = new Divide();
        divide.Children.Add(DivideSymbol.Parse(token));

        return divide;
    }

    public override ASTNode? ToAST()
    {
        return Children[0].ToAST();
    }
}

public class DivideSymbol : Terminal, IParsableTerminal
{
    public DivideSymbol(Token token) : base(token) {} 

    public static Terminal Parse(Token token)
    {
        if(token.Definition != TokenType.DIVIDE) return null; 

        return new DivideSymbol(token);
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}
