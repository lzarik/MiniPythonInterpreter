namespace Grammar;

public class Token
{
    public string Lexeme { get; private set; }
    public TokenType Definition { get; private set; }
    public int Column { get; private set; }
    public int LineNumber { get; private set; }
    public string ErrorMessage {get; private set; }

    public Token(string symbol, TokenType definition, int characterPosition, int lineNumber, string errorMessage = "")
    {
        this.Lexeme = symbol;
        this.Definition = definition;
        this.Column = characterPosition;
        this.LineNumber = lineNumber; 
        this.ErrorMessage = errorMessage; 
    }

    public override string ToString()
    {
        return $"LEXEME: {Lexeme} | DEFINITION: {Definition} | COL: {Column} | LINE # {LineNumber}";
    }
}
