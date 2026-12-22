using System.Reflection.Metadata.Ecma335;
using Grammar;

public abstract class Node
{
    public Token Token { get; private set; }
    public List<Node> Children;
    public Node(Token token)
    {
        this.Token = token;
        Children = new List<Node>();
    }

    public abstract Node Parse();
}

public class Integer : Node
{
    public Integer(Token token) : base(token)
    {
    }

    public override Node Parse()
    {
        if(Token.Definition != TokenType.NUMBER) return null; 

        return this;
    }
}

public class Variable : Node
{
    public Variable(Token token) : base(token)
    {
    }

    public override Node Parse()
    {
        if(Token.Definition != TokenType.VARIABLE) return null; 

        return this;
    }
}

public class Term : Node
{
    public Term(Token token) : base(token)
    {
    }

    public override Node Parse()
    {
        Variable tryVariable = new Variable(Token);
        Node result = tryVariable.Parse();
        
        if(result != null) return result;

        Integer integer = new Integer(Token);

        return integer.Parse();; 
    }
}

public class Expression : Node
{
    public Expression(Token token) : base(token)
    {
    }

    public override Node Parse()
    {
        Term firstNode = new Term(Token); 
        Node firstChild = firstNode.Parse(); 

        this.Children.Add(firstChild);

        return this;
    }
}

public class Statement : Node
{
    public Statement(Token token) : base(token)
    {
    }

    public override Node Parse()
    {
        Expression expression = new Expression(Token); 

        return expression.Parse();
    }
}