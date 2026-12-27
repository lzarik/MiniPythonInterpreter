using System.Text;
using System.Text.RegularExpressions;
using Grammar;

namespace Lexer;


public enum States
{
    START,
    NUMBER,
    LETTER,
    STAR,
    STARSTAR,
    SLASH,
    PLUS,
    EQUALS,
    DASH,
    UNDERSCORE,
    WHITESPACE,
    NEWLINE,
    LINE_START,   
    INDENTATION,  
    LPAREN,
    RPAREN,
    COLON,
    IF,
    WHILE,
    UNRECOGNIZED,
    DEAD,

}

public class Lexer
{
    private static Dictionary<(States, CharacterClass), States> Transitions = new Dictionary<(States, CharacterClass), States>()
    {
        [(States.START, CharacterClass.DIGIT)] = States.NUMBER,
        [(States.START, CharacterClass.LETTER)] = States.LETTER,
        [(States.START, CharacterClass.WHITESPACE)] = States.WHITESPACE,
        [(States.START, CharacterClass.PLUS)] = States.PLUS,
        [(States.START, CharacterClass.NEGATIVE)] = States.DASH,
        [(States.START, CharacterClass.MULTIPLY)] = States.STAR,
        [(States.START, CharacterClass.DIVIDE)] = States.SLASH,
        [(States.START, CharacterClass.EQUALS)] = States.EQUALS,
        [(States.START, CharacterClass.INVALID)] = States.UNRECOGNIZED,
        [(States.START, CharacterClass.NEWLINE)] = States.NEWLINE,
        [(States.START, CharacterClass.LPAREN)] = States.LPAREN,
        [(States.START, CharacterClass.RPAREN)] = States.RPAREN,
        [(States.START, CharacterClass.COLON)] = States.COLON,

        [(States.NUMBER, CharacterClass.DIGIT)] = States.NUMBER,
        [(States.NUMBER, CharacterClass.LETTER)] = States.UNRECOGNIZED,
        [(States.NUMBER, CharacterClass.WHITESPACE)] = States.DEAD,
        [(States.NUMBER, CharacterClass.PLUS)] = States.DEAD,
        [(States.NUMBER, CharacterClass.NEGATIVE)] = States.DEAD,
        [(States.NUMBER, CharacterClass.MULTIPLY)] = States.DEAD,
        [(States.NUMBER, CharacterClass.DIVIDE)] = States.DEAD,
        [(States.NUMBER, CharacterClass.EQUALS)] = States.DEAD,
        [(States.NUMBER, CharacterClass.INVALID)] = States.DEAD,
        [(States.NUMBER, CharacterClass.NEWLINE)] = States.DEAD,
        [(States.NUMBER, CharacterClass.LPAREN)] = States.DEAD,
        [(States.NUMBER, CharacterClass.RPAREN)] = States.DEAD,
        [(States.NUMBER, CharacterClass.COLON)] = States.DEAD,

        [(States.LETTER, CharacterClass.DIGIT)] = States.LETTER,
        [(States.LETTER, CharacterClass.LETTER)] = States.LETTER,
        [(States.LETTER, CharacterClass.WHITESPACE)] = States.DEAD,
        [(States.LETTER, CharacterClass.PLUS)] = States.DEAD,
        [(States.LETTER, CharacterClass.NEGATIVE)] = States.DEAD,
        [(States.LETTER, CharacterClass.MULTIPLY)] = States.DEAD,
        [(States.LETTER, CharacterClass.DIVIDE)] = States.DEAD,
        [(States.LETTER, CharacterClass.EQUALS)] = States.DEAD,
        [(States.LETTER, CharacterClass.INVALID)] = States.DEAD,
        [(States.LETTER, CharacterClass.NEWLINE)] = States.DEAD,
        [(States.LETTER, CharacterClass.LPAREN)] = States.DEAD,
        [(States.LETTER, CharacterClass.RPAREN)] = States.DEAD,
        [(States.LETTER, CharacterClass.COLON)] = States.DEAD,

        [(States.UNDERSCORE, CharacterClass.DIGIT)] = States.LETTER,
        [(States.UNDERSCORE, CharacterClass.LETTER)] = States.LETTER,
        [(States.UNDERSCORE, CharacterClass.WHITESPACE)] = States.DEAD,
        [(States.UNDERSCORE, CharacterClass.PLUS)] = States.DEAD,
        [(States.UNDERSCORE, CharacterClass.NEGATIVE)] = States.DEAD,
        [(States.UNDERSCORE, CharacterClass.MULTIPLY)] = States.DEAD,
        [(States.UNDERSCORE, CharacterClass.DIVIDE)] = States.DEAD,
        [(States.UNDERSCORE, CharacterClass.EQUALS)] = States.DEAD,
        [(States.UNDERSCORE, CharacterClass.INVALID)] = States.DEAD,
        [(States.UNDERSCORE, CharacterClass.NEWLINE)] = States.DEAD,
        [(States.UNDERSCORE, CharacterClass.LPAREN)] = States.DEAD,
        [(States.UNDERSCORE, CharacterClass.RPAREN)] = States.DEAD,
        [(States.UNDERSCORE, CharacterClass.COLON)] = States.DEAD,

        [(States.WHITESPACE, CharacterClass.DIGIT)] = States.DEAD,
        [(States.WHITESPACE, CharacterClass.LETTER)] = States.DEAD,
        [(States.WHITESPACE, CharacterClass.WHITESPACE)] = States.WHITESPACE,
        [(States.WHITESPACE, CharacterClass.PLUS)] = States.DEAD,
        [(States.WHITESPACE, CharacterClass.NEGATIVE)] = States.DEAD,
        [(States.WHITESPACE, CharacterClass.MULTIPLY)] = States.DEAD,
        [(States.WHITESPACE, CharacterClass.DIVIDE)] = States.DEAD,
        [(States.WHITESPACE, CharacterClass.EQUALS)] = States.DEAD,
        [(States.WHITESPACE, CharacterClass.INVALID)] = States.DEAD,
        [(States.WHITESPACE, CharacterClass.NEWLINE)] = States.DEAD,
        [(States.WHITESPACE, CharacterClass.LPAREN)] = States.DEAD,
        [(States.WHITESPACE, CharacterClass.RPAREN)] = States.DEAD,
        [(States.WHITESPACE, CharacterClass.COLON)] = States.DEAD,

        [(States.PLUS, CharacterClass.DIGIT)] = States.DEAD,
        [(States.PLUS, CharacterClass.LETTER)] = States.DEAD,
        [(States.PLUS, CharacterClass.WHITESPACE)] = States.DEAD,
        [(States.PLUS, CharacterClass.PLUS)] = States.DEAD,
        [(States.PLUS, CharacterClass.NEGATIVE)] = States.DEAD,
        [(States.PLUS, CharacterClass.MULTIPLY)] = States.DEAD,
        [(States.PLUS, CharacterClass.DIVIDE)] = States.DEAD,
        [(States.PLUS, CharacterClass.EQUALS)] = States.DEAD,
        [(States.PLUS, CharacterClass.INVALID)] = States.DEAD,
        [(States.PLUS, CharacterClass.NEWLINE)] = States.DEAD,
        [(States.PLUS, CharacterClass.LPAREN)] = States.DEAD,
        [(States.PLUS, CharacterClass.RPAREN)] = States.DEAD,
        [(States.PLUS, CharacterClass.COLON)] = States.DEAD,

        [(States.DASH, CharacterClass.DIGIT)] = States.DEAD,
        [(States.DASH, CharacterClass.LETTER)] = States.DEAD,
        [(States.DASH, CharacterClass.WHITESPACE)] = States.DEAD,
        [(States.DASH, CharacterClass.PLUS)] = States.DEAD,
        [(States.DASH, CharacterClass.NEGATIVE)] = States.DEAD,
        [(States.DASH, CharacterClass.MULTIPLY)] = States.DEAD,
        [(States.DASH, CharacterClass.DIVIDE)] = States.DEAD,
        [(States.DASH, CharacterClass.EQUALS)] = States.DEAD,
        [(States.DASH, CharacterClass.INVALID)] = States.DEAD,
        [(States.DASH, CharacterClass.NEWLINE)] = States.DEAD,
        [(States.DASH, CharacterClass.LPAREN)] = States.DEAD,
        [(States.DASH, CharacterClass.RPAREN)] = States.DEAD,
        [(States.DASH, CharacterClass.COLON)] = States.DEAD,

        [(States.SLASH, CharacterClass.DIGIT)] = States.DEAD,
        [(States.SLASH, CharacterClass.LETTER)] = States.DEAD,
        [(States.SLASH, CharacterClass.WHITESPACE)] = States.DEAD,
        [(States.SLASH, CharacterClass.PLUS)] = States.DEAD,
        [(States.SLASH, CharacterClass.NEGATIVE)] = States.DEAD,
        [(States.SLASH, CharacterClass.MULTIPLY)] = States.DEAD,
        [(States.SLASH, CharacterClass.DIVIDE)] = States.DEAD,
        [(States.SLASH, CharacterClass.EQUALS)] = States.DEAD,
        [(States.SLASH, CharacterClass.INVALID)] = States.DEAD,
        [(States.SLASH, CharacterClass.NEWLINE)] = States.DEAD,
        [(States.SLASH, CharacterClass.LPAREN)] = States.DEAD,
        [(States.SLASH, CharacterClass.RPAREN)] = States.DEAD,
        [(States.SLASH, CharacterClass.COLON)] = States.DEAD,

        [(States.STAR, CharacterClass.DIGIT)] = States.DEAD,
        [(States.STAR, CharacterClass.LETTER)] = States.DEAD,
        [(States.STAR, CharacterClass.WHITESPACE)] = States.DEAD,
        [(States.STAR, CharacterClass.PLUS)] = States.DEAD,
        [(States.STAR, CharacterClass.NEGATIVE)] = States.DEAD,
        [(States.STAR, CharacterClass.MULTIPLY)] = States.STARSTAR,
        [(States.STAR, CharacterClass.DIVIDE)] = States.DEAD,
        [(States.STAR, CharacterClass.EQUALS)] = States.DEAD,
        [(States.STAR, CharacterClass.INVALID)] = States.DEAD,
        [(States.STAR, CharacterClass.NEWLINE)] = States.DEAD,
        [(States.STAR, CharacterClass.LPAREN)] = States.DEAD,
        [(States.STAR, CharacterClass.RPAREN)] = States.DEAD,
        [(States.STAR, CharacterClass.COLON)] = States.DEAD,

        [(States.STARSTAR, CharacterClass.DIGIT)] = States.DEAD,
        [(States.STARSTAR, CharacterClass.LETTER)] = States.DEAD,
        [(States.STARSTAR, CharacterClass.WHITESPACE)] = States.DEAD,
        [(States.STARSTAR, CharacterClass.PLUS)] = States.DEAD,
        [(States.STARSTAR, CharacterClass.NEGATIVE)] = States.DEAD,
        [(States.STARSTAR, CharacterClass.MULTIPLY)] = States.DEAD,
        [(States.STARSTAR, CharacterClass.DIVIDE)] = States.DEAD,
        [(States.STARSTAR, CharacterClass.EQUALS)] = States.DEAD,
        [(States.STARSTAR, CharacterClass.INVALID)] = States.DEAD,
        [(States.STARSTAR, CharacterClass.NEWLINE)] = States.DEAD,
        [(States.STARSTAR, CharacterClass.LPAREN)] = States.DEAD,
        [(States.STARSTAR, CharacterClass.RPAREN)] = States.DEAD,
        [(States.STARSTAR, CharacterClass.COLON)] = States.DEAD,

        [(States.EQUALS, CharacterClass.DIGIT)] = States.DEAD,
        [(States.EQUALS, CharacterClass.LETTER)] = States.DEAD,
        [(States.EQUALS, CharacterClass.WHITESPACE)] = States.DEAD,
        [(States.EQUALS, CharacterClass.PLUS)] = States.DEAD,
        [(States.EQUALS, CharacterClass.NEGATIVE)] = States.DEAD,
        [(States.EQUALS, CharacterClass.MULTIPLY)] = States.DEAD,
        [(States.EQUALS, CharacterClass.DIVIDE)] = States.DEAD,
        [(States.EQUALS, CharacterClass.EQUALS)] = States.DEAD,
        [(States.EQUALS, CharacterClass.INVALID)] = States.DEAD,
        [(States.EQUALS, CharacterClass.NEWLINE)] = States.DEAD,
        [(States.EQUALS, CharacterClass.LPAREN)] = States.DEAD,
        [(States.EQUALS, CharacterClass.RPAREN)] = States.DEAD,
        [(States.EQUALS, CharacterClass.COLON)] = States.DEAD,

        // Consecutive newline characters ("\r\n", blank lines) collapse into one NEWLINE token.
        [(States.NEWLINE, CharacterClass.DIGIT)] = States.DEAD,
        [(States.NEWLINE, CharacterClass.LETTER)] = States.DEAD,
        [(States.NEWLINE, CharacterClass.WHITESPACE)] = States.DEAD,
        [(States.NEWLINE, CharacterClass.PLUS)] = States.DEAD,
        [(States.NEWLINE, CharacterClass.NEGATIVE)] = States.DEAD,
        [(States.NEWLINE, CharacterClass.MULTIPLY)] = States.DEAD,
        [(States.NEWLINE, CharacterClass.DIVIDE)] = States.DEAD,
        [(States.NEWLINE, CharacterClass.EQUALS)] = States.DEAD,
        [(States.NEWLINE, CharacterClass.INVALID)] = States.DEAD,
        [(States.NEWLINE, CharacterClass.NEWLINE)] = States.NEWLINE,
        [(States.NEWLINE, CharacterClass.LPAREN)] = States.DEAD,
        [(States.NEWLINE, CharacterClass.RPAREN)] = States.DEAD,
        [(States.NEWLINE, CharacterClass.COLON)] = States.DEAD,

        // At the start of a line only whitespace is consumed. Anything else goes DEAD right away,
        // which means "indentation width 0", and the next pass lexes it from START as usual.
        [(States.LINE_START, CharacterClass.DIGIT)] = States.DEAD,
        [(States.LINE_START, CharacterClass.LETTER)] = States.DEAD,
        [(States.LINE_START, CharacterClass.WHITESPACE)] = States.INDENTATION,
        [(States.LINE_START, CharacterClass.PLUS)] = States.DEAD,
        [(States.LINE_START, CharacterClass.NEGATIVE)] = States.DEAD,
        [(States.LINE_START, CharacterClass.MULTIPLY)] = States.DEAD,
        [(States.LINE_START, CharacterClass.DIVIDE)] = States.DEAD,
        [(States.LINE_START, CharacterClass.EQUALS)] = States.DEAD,
        [(States.LINE_START, CharacterClass.INVALID)] = States.DEAD,
        [(States.LINE_START, CharacterClass.NEWLINE)] = States.DEAD,
        [(States.LINE_START, CharacterClass.LPAREN)] = States.DEAD,
        [(States.LINE_START, CharacterClass.RPAREN)] = States.DEAD,
        [(States.LINE_START, CharacterClass.COLON)] = States.DEAD,

        [(States.INDENTATION, CharacterClass.DIGIT)] = States.DEAD,
        [(States.INDENTATION, CharacterClass.LETTER)] = States.DEAD,
        [(States.INDENTATION, CharacterClass.WHITESPACE)] = States.INDENTATION,
        [(States.INDENTATION, CharacterClass.PLUS)] = States.DEAD,
        [(States.INDENTATION, CharacterClass.NEGATIVE)] = States.DEAD,
        [(States.INDENTATION, CharacterClass.MULTIPLY)] = States.DEAD,
        [(States.INDENTATION, CharacterClass.DIVIDE)] = States.DEAD,
        [(States.INDENTATION, CharacterClass.EQUALS)] = States.DEAD,
        [(States.INDENTATION, CharacterClass.INVALID)] = States.DEAD,
        [(States.INDENTATION, CharacterClass.NEWLINE)] = States.DEAD,
        [(States.INDENTATION, CharacterClass.LPAREN)] = States.DEAD,
        [(States.INDENTATION, CharacterClass.RPAREN)] = States.DEAD,
        [(States.INDENTATION, CharacterClass.COLON)] = States.DEAD,

        [(States.LPAREN, CharacterClass.DIGIT)] = States.DEAD,
        [(States.LPAREN, CharacterClass.LETTER)] = States.DEAD,
        [(States.LPAREN, CharacterClass.WHITESPACE)] = States.DEAD,
        [(States.LPAREN, CharacterClass.PLUS)] = States.DEAD,
        [(States.LPAREN, CharacterClass.NEGATIVE)] = States.DEAD,
        [(States.LPAREN, CharacterClass.MULTIPLY)] = States.DEAD,
        [(States.LPAREN, CharacterClass.DIVIDE)] = States.DEAD,
        [(States.LPAREN, CharacterClass.EQUALS)] = States.DEAD,
        [(States.LPAREN, CharacterClass.INVALID)] = States.DEAD,
        [(States.LPAREN, CharacterClass.NEWLINE)] = States.DEAD,
        [(States.LPAREN, CharacterClass.LPAREN)] = States.DEAD,
        [(States.LPAREN, CharacterClass.RPAREN)] = States.DEAD,
        [(States.LPAREN, CharacterClass.COLON)] = States.DEAD,

        [(States.RPAREN, CharacterClass.DIGIT)] = States.DEAD,
        [(States.RPAREN, CharacterClass.LETTER)] = States.DEAD,
        [(States.RPAREN, CharacterClass.WHITESPACE)] = States.DEAD,
        [(States.RPAREN, CharacterClass.PLUS)] = States.DEAD,
        [(States.RPAREN, CharacterClass.NEGATIVE)] = States.DEAD,
        [(States.RPAREN, CharacterClass.MULTIPLY)] = States.DEAD,
        [(States.RPAREN, CharacterClass.DIVIDE)] = States.DEAD,
        [(States.RPAREN, CharacterClass.EQUALS)] = States.DEAD,
        [(States.RPAREN, CharacterClass.INVALID)] = States.DEAD,
        [(States.RPAREN, CharacterClass.NEWLINE)] = States.DEAD,
        [(States.RPAREN, CharacterClass.LPAREN)] = States.DEAD,
        [(States.RPAREN, CharacterClass.RPAREN)] = States.DEAD,
        [(States.RPAREN, CharacterClass.COLON)] = States.DEAD,

        [(States.COLON, CharacterClass.DIGIT)] = States.DEAD,
        [(States.COLON, CharacterClass.LETTER)] = States.DEAD,
        [(States.COLON, CharacterClass.WHITESPACE)] = States.DEAD,
        [(States.COLON, CharacterClass.PLUS)] = States.DEAD,
        [(States.COLON, CharacterClass.NEGATIVE)] = States.DEAD,
        [(States.COLON, CharacterClass.MULTIPLY)] = States.DEAD,
        [(States.COLON, CharacterClass.DIVIDE)] = States.DEAD,
        [(States.COLON, CharacterClass.EQUALS)] = States.DEAD,
        [(States.COLON, CharacterClass.INVALID)] = States.DEAD,
        [(States.COLON, CharacterClass.NEWLINE)] = States.DEAD,
        [(States.COLON, CharacterClass.LPAREN)] = States.DEAD,
        [(States.COLON, CharacterClass.RPAREN)] = States.DEAD,
        [(States.COLON, CharacterClass.COLON)] = States.DEAD,
    };

    private static Dictionary<States, TokenType> AcceptingStates = new Dictionary<States, TokenType>()
    {
        [States.NUMBER] = TokenType.NUMBER,
        [States.LETTER] = TokenType.VARIABLE,
        [States.PLUS] = TokenType.ADD,
        [States.DASH] = TokenType.SUBTRACT,
        [States.STAR] = TokenType.MULTIPLY,
        [States.SLASH] = TokenType.DIVIDE,
        [States.STARSTAR] = TokenType.EXPONENT,
        [States.EQUALS] = TokenType.ASSIGN,
        [States.WHITESPACE] = TokenType.WHITESPACE,
        [States.NEWLINE] = TokenType.NEWLINE,
        [States.LPAREN] = TokenType.LPAREN,
        [States.RPAREN] = TokenType.RPAREN,
        [States.COLON] = TokenType.COLON,
        [States.IF] = TokenType.IF,
        [States.WHILE] = TokenType.WHILE,
    };

    // Keywords are spelled like variables, so they are lexed in the LETTER state.
    // Once the whole word is captured, an exact match moves it to the keyword's own accepting state.
    private static Dictionary<string, States> Keywords = new Dictionary<string, States>()
    {
        ["if"] = States.IF,
        ["while"] = States.WHILE,
    };

    private static CharacterClass GetCharacterClass(char character)
    {
        if(char.IsAsciiDigit(character)) return CharacterClass.DIGIT;

        else if(char.IsAsciiLetter(character) || character == '_') return CharacterClass.LETTER;

        switch(character)
        {
            case '+':
            {
                return CharacterClass.PLUS;
            }
            case '-':
            {
                return CharacterClass.NEGATIVE;
            }
            case '*':
            {
                return CharacterClass.MULTIPLY;
            }
            case '/':
            {
                return CharacterClass.DIVIDE;
            }
            case '(':
            {
                return CharacterClass.LPAREN;
            }
            case ')':
            {
                return CharacterClass.RPAREN;
            }
            case ':':
            {
                return CharacterClass.COLON;
            }
            case '=':
            {
                return CharacterClass.EQUALS;
            }
            case ' ':
            case '\t':
            {
                return CharacterClass.WHITESPACE;
            }
            case '\r':
            case '\n':
            {
                return CharacterClass.NEWLINE;
            }
        }

        return CharacterClass.INVALID;
    }
    private static void HandleIndentation(int width, Stack<int> indentStack, List<Token> tokens, int position, int lineNumber)
    {
        if(width > indentStack.Peek())
        {
            indentStack.Push(width);
            tokens.Add(new Token("", TokenType.INDENT, position, lineNumber));
            return;
        }

        while(width < indentStack.Peek())
        {
            indentStack.Pop();
            tokens.Add(new Token("", TokenType.DEDENT, position, lineNumber));
        }

        if(width != indentStack.Peek())
        {
            tokens.Add(new Token("", TokenType.INVALID, position, lineNumber, "Dedent does not match any outer indentation level"));
        }
    }

    public static List<Token> Tokenize(string input)
    {
        List<Token> tokens = new List<Token>();
        int lineNumber = 0;

        
        Stack<int> indentStack = new Stack<int>();
        indentStack.Push(0);
        bool atLineStart = true;

        for(int i = 0; i < input.Length;)
        {
            StringBuilder runningTokenSymbol = new StringBuilder();

            States currentState = atLineStart ? States.LINE_START : States.START;
            States nextState = currentState; 
            CharacterClass charClass = CharacterClass.INVALID;

            int runningCount = 0; 

            while(nextState != States.DEAD && nextState != States.UNRECOGNIZED && i + runningCount < input.Length)
            {
                charClass = GetCharacterClass(input[i + runningCount]);
                nextState = Transitions[(currentState, charClass)];

                if(currentState == States.START)
                {
                    
                }
                
                if(nextState == States.UNRECOGNIZED || nextState == States.DEAD) break; 
                
                currentState = nextState; 
                runningTokenSymbol.Append(input[i + runningCount]);
                runningCount++;
                
            }

            if(atLineStart)
            {
                atLineStart = false;

                bool blankLine = i + runningCount >= input.Length
                    || GetCharacterClass(input[i + runningCount]) == CharacterClass.NEWLINE;

                if(!blankLine) HandleIndentation(runningCount, indentStack, tokens, i, lineNumber);

                i += runningCount;
                continue;
            }

            string capturedString = runningTokenSymbol.ToString();

            if(currentState == States.LETTER && Keywords.TryGetValue(capturedString, out States keywordState))
            {
                currentState = keywordState;
            }

            Token token = new Token(capturedString, nextState == States.UNRECOGNIZED ? TokenType.INVALID : AcceptingStates[currentState], i, lineNumber);

            tokens.Add(token);

            if(currentState == States.NEWLINE)
            {
                lineNumber += capturedString.Count(c => c == '\n');
                atLineStart = true;
            }

            i += runningCount;
        }

        while(indentStack.Peek() > 0)
        {
            indentStack.Pop();
            tokens.Add(new Token("", TokenType.DEDENT, input.Length, lineNumber));
        }

        return tokens;
    }
}
