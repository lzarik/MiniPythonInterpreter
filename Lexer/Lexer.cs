namespace Lexer;


public enum TokenCategory
{
    NO_CATEGORY,
    NUMBER,
    LETTER,
    OPERATOR,
    WHITESPACE,
}
public enum TokenDefinitions
{
   
    ADD,
    SUBTRACT,
    MULTIPLY,
    DIVIDE,
    WHITESPACE,
    INT,
    WHILE,
    FOR,
};

public class Token
{
    public string Lexeme { get; private set; }
    public TokenDefinitions Definition { get; private set; }

    public Token(string symbol, TokenDefinitions definition)
    {
        this.Lexeme = symbol;
        this.Definition = definition;
    }

    public override string ToString()
    {
        return $"LEXEME: {Lexeme} | DEFINITION: {Definition}";
    }
}

public class Lexer
{
      private static OrderedDictionary<TokenDefinitions, string> LetterTokens = new OrderedDictionary<TokenDefinitions, string>()
    {
        { TokenDefinitions.WHILE, @"^while$" },
        { TokenDefinitions.FOR, @"^for$" },
    };

    private static OrderedDictionary<TokenDefinitions, string> OperatorTokens = new OrderedDictionary<TokenDefinitions, string>()
    {
        { TokenDefinitions.ADD, @"^\+$" },
        { TokenDefinitions.SUBTRACT, @"^-$" },
        { TokenDefinitions.MULTIPLY, @"^\*$" },
        { TokenDefinitions.DIVIDE, @"^/$" },
    };

    private static OrderedDictionary<TokenDefinitions, string> WhitespaceTokens = new OrderedDictionary<TokenDefinitions, string>()
    {
        { TokenDefinitions.WHITESPACE, @"^[ \t]+$" },
    };

    private static OrderedDictionary<TokenDefinitions, string> NumberTokens = new OrderedDictionary<TokenDefinitions, string>()
    {
        { TokenDefinitions.INT, @"^\d+$" },
    };

    private static Dictionary<TokenCategory, OrderedDictionary<TokenDefinitions, string>> TokensByCategory = new Dictionary<TokenCategory, OrderedDictionary<TokenDefinitions, string>>()
    {
        { TokenCategory.LETTER, LetterTokens },
        { TokenCategory.OPERATOR, OperatorTokens },
        { TokenCategory.WHITESPACE, WhitespaceTokens },
        { TokenCategory.NUMBER, NumberTokens },
    };
}
