public enum NodeTypes
{
    Expression,
    Terminal,
    Unknown,
}

public class Node
{
    public NodeTypes Type { get; set; }
    public string Symbol = string.Empty;
    public TokenType TokenType;
    public Node? LeftChild;
    public Node? RightChild;
    public Node(NodeTypes type)
    {
        this.Type = type;
    }
    public Node(NodeTypes type, TokenType tokenType, string symbol)
    {
        this.Type = type;
        this.TokenType = tokenType;
        this.Symbol = symbol;
    }
}

public class Production : Node
{
    public Production() : base(NodeTypes.Unknown)
    {
    }
    public Production(NodeTypes type, TokenType tokenType, string symbol) : base(type, tokenType, symbol)
    {
    }
}
public class Terminal : Node
{
    public Terminal(TokenType tokenType, string symbol) : base(NodeTypes.Terminal, tokenType, symbol)
    {
    }
}