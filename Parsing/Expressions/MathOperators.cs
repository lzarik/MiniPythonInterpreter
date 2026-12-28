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

public class PlusSymbol : Terminal, IParsableTerminal
{
    public PlusSymbol(string symbol) : base(symbol) {} 

    public static Terminal Parse(Token token)
    {
        if(token.Definition != TokenType.ADD) return null; 

        return new PlusSymbol(token.Lexeme);
    }

    public override ASTNode? ToAST()
    {
        return new PlusAST();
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

public class MinusSymbol : Terminal, IParsableTerminal
{
    public MinusSymbol(string symbol) : base(symbol) {} 

    public static Terminal Parse(Token token)
    {
        if(token.Definition != TokenType.SUBTRACT) return null; 

        return new MinusSymbol(token.Lexeme);
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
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

public class MultiplySymbol : Terminal, IParsableTerminal
{
    public MultiplySymbol(string symbol) : base(symbol) {} 

    public static Terminal Parse(Token token)
    {
        if(token.Definition != TokenType.MULTIPLY) return null; 

        return new MultiplySymbol(token.Lexeme);
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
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

public class DivideSymbol : Terminal, IParsableTerminal
{
    public DivideSymbol(string symbol) : base(symbol) {} 

    public static Terminal Parse(Token token)
    {
        if(token.Definition != TokenType.DIVIDE) return null; 

        return new DivideSymbol(token.Lexeme);
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}
