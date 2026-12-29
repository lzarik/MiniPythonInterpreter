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
    EQUALSEQUALS,
    DASH,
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
    // Only the real moves are listed. A missing entry means DEAD: the token ends here.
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

        [(States.LETTER, CharacterClass.DIGIT)] = States.LETTER,
        [(States.LETTER, CharacterClass.LETTER)] = States.LETTER,

        [(States.WHITESPACE, CharacterClass.WHITESPACE)] = States.WHITESPACE,

        [(States.STAR, CharacterClass.MULTIPLY)] = States.STARSTAR,

        [(States.EQUALS, CharacterClass.EQUALS)] = States.EQUALSEQUALS,

        // Consecutive newline characters ("\r\n", blank lines) collapse into one NEWLINE token.
        [(States.NEWLINE, CharacterClass.NEWLINE)] = States.NEWLINE,

        // At the start of a line only whitespace is consumed. Anything else goes DEAD right away,
        // which means "indentation width 0", and the next pass lexes it from START as usual.
        [(States.LINE_START, CharacterClass.WHITESPACE)] = States.INDENTATION,

        [(States.INDENTATION, CharacterClass.WHITESPACE)] = States.INDENTATION,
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
        [States.EQUALSEQUALS] = TokenType.EQUALSEQUALS,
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
                if(!Transitions.TryGetValue((currentState, charClass), out nextState)) nextState = States.DEAD;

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

        if(tokens[tokens.Count - 1].Definition != TokenType.NEWLINE)
        {
            tokens.Add(new Token("\n", TokenType.NEWLINE, 0, lineNumber));
        }
        
        while(indentStack.Peek() > 0)
        {
            indentStack.Pop();
            tokens.Add(new Token("", TokenType.DEDENT, input.Length, lineNumber));
        }

        tokens.Add(new Token("EOF", TokenType.EOF, 0, lineNumber));

        return tokens;
    }
}
