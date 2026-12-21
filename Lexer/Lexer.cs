using System.Text;
using System.Text.RegularExpressions;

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
    INVALID,
};

public class Token
{
    public string Lexeme { get; private set; }
    public TokenDefinitions Definition { get; private set; }
    public int Column { get; private set; }
    public int LineNumber { get; private set; }

    public Token(string symbol, TokenDefinitions definition, int characterPosition, int lineNumber)
    {
        this.Lexeme = symbol;
        this.Definition = definition;
        this.Column = characterPosition;
        this.LineNumber = lineNumber; 
    }

    public override string ToString()
    {
        return $"LEXEME: {Lexeme} | DEFINITION: {Definition} | COL: {Column} | LINE # {LineNumber}";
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

    private static OrderedDictionary<TokenDefinitions, string> InvalidTokens = new OrderedDictionary<TokenDefinitions, string>()
    {
        {TokenDefinitions.INVALID, "Invalid!!"},
    };

    private static Dictionary<TokenCategory, OrderedDictionary<TokenDefinitions, string>> TokensByCategory = new Dictionary<TokenCategory, OrderedDictionary<TokenDefinitions, string>>()
    {
        { TokenCategory.LETTER, LetterTokens },
        { TokenCategory.OPERATOR, OperatorTokens },
        { TokenCategory.WHITESPACE, WhitespaceTokens },
        { TokenCategory.NUMBER, NumberTokens },
        { TokenCategory.NO_CATEGORY, InvalidTokens}
    };


    public static List<Token> Tokenize(string input)
    {
        List<Token> tokens = new List<Token>();
        int lineNumber = 0; 

        for(int i = 0; i < input.Length;)
        {
            StringBuilder runningTokenSymbol = new StringBuilder();
            int runningCount = 0; 
            

            TokenCategory startCategory = TokenCategory.NO_CATEGORY; 
            TokenCategory currentCategory = startCategory; 

            bool isStart = true; 

            while(startCategory == currentCategory && i + runningCount < input.Length)
            {
                char currCharacter = input[i + runningCount];

                if(char.IsDigit(currCharacter)) currentCategory = TokenCategory.NUMBER;
                
                else if(char.IsWhiteSpace(currCharacter)) currentCategory = TokenCategory.WHITESPACE; 
                
                else if(char.IsLetter(currCharacter)) currentCategory = TokenCategory.LETTER;
                
                else if(char.IsSymbol(currCharacter) | char.IsPunctuation(currCharacter)) currentCategory = TokenCategory.OPERATOR;

                if(isStart)
                {
                    startCategory = currentCategory; 
                    isStart = false;
                }

                if(startCategory != currentCategory) break; 

                runningTokenSymbol.Append(currCharacter); 
                runningCount++;
            }

            string capturedString = runningTokenSymbol.ToString();

            OrderedDictionary<TokenDefinitions, string> regexToTry = TokensByCategory[startCategory]; 

            foreach(KeyValuePair<TokenDefinitions, string> keyValuePair in regexToTry)
            {
                if(keyValuePair.Key == TokenDefinitions.INVALID)
                {
                    Token invalidToken = new Token(capturedString, keyValuePair.Key, i, lineNumber);
                    tokens.Add(invalidToken);
                    break;
                }
                if(!Regex.IsMatch(capturedString, keyValuePair.Value)) continue;

                Token token = new Token(capturedString, keyValuePair.Key, i, lineNumber);
                tokens.Add(token);
            }
    
            i += runningCount; 
        }

        return tokens; 
    }
}
