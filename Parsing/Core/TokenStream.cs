using Grammar; 

public class ParseException : Exception
{
    public string ErrorMessage;

    public ParseException(string errorMessage) => this.ErrorMessage = errorMessage; 
}

public class TokenStream
{
    private int current = 0;
    private List<Token> tokens;

    public TokenStream(List<Token> tokens) => this.tokens = tokens;

    public Token Peek() => tokens[current]; 

    public Token Advance()
    {
        Token token = tokens[current];

        if(token.Definition != TokenType.EOF) current++;

        return token; 
    }

    public bool Check(TokenType type) => type == Peek().Definition;
    public Terminal Expect(TokenType type, string context)
    {
        if(!Check(type)) throw new ParseException($"expected {type} at {context}, found {Peek().Definition}");

        return new Terminal(Advance()); 
    }
}