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

}
