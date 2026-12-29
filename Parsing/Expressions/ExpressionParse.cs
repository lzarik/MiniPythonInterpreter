using System.Runtime.InteropServices;
using Grammar;

/*
    expression ::= disjunction
    disjunction ::= conjunction ("or" conjunction)*
    conjunction ::= inversion ("and" inversion)*
    inversion ::= "not" inversion | comparison
    comparison ::= sum ((compare_op sum))* 
    sum ::= term (("+" | "-") term)*
    term ::= factor (("*"|"//"|"%") factor)*
    factor ::= "-" factor | power
    power ::= primary ("**" factor)? 
    primary ::= atom TRAILING*
    TRAILING ::= . NAME | "(" ARGS ")" | "[" SLICE "]"
*/

public class Atom : Production<Atom>, IParsableProduction
{
    private static Dictionary<TokenType, GetTerminal> TokenTypeToTerminal = new Dictionary<TokenType, GetTerminal>()
    {
      [TokenType.VARIABLE] = Variable.Parse, 
      [TokenType.NUMBER] = Integer.Parse, 
    };
    public static Production Parse(ref ReadOnlySpan<Token> tokens)
    {
        Atom atom = new Atom(); 

        Terminal atomTerminal = TokenTypeToTerminal[tokens[FIRST_TOKEN].Definition].Invoke(tokens[FIRST_TOKEN]);

        if(atomTerminal is null) return null; 

        atom.Children.Add(atomTerminal);
        tokens = tokens.Slice(1); 

        return atom; 
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}

public class Primary : Production<Primary>, IParsableProduction
{
    public static Production Parse(ref ReadOnlySpan<Token> tokens)
    {
        Primary primary = new Primary();

        Production atom = Atom.Parse(ref tokens);
        primary.Children.Add(atom);

        return primary; 
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}

public class Power : Production<Power>, IParsableProduction
{
    public static Production Parse(ref ReadOnlySpan<Token> tokens)
    {
        Power power = new Power();

        Production primary = Primary.Parse(ref tokens);
        power.Children.Add(primary);

        return power;
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}

public class Factor : Production<Factor>, IParsableProduction
{
    public static Production Parse(ref ReadOnlySpan<Token> tokens)
    {
        Factor factor = new Factor();

        if(tokens[FIRST_TOKEN].Lexeme == "-")
        {
            throw new  NotImplementedException("You haven't done this case yet in factor");
        }
        else
        {
            Production power = Power.Parse(ref tokens);

            factor.Children.Add(power);

            return factor;
        }
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}

public class Term : Production<Term>, IParsableProduction
{
    private static Dictionary<TokenType, GetTerminal> TokenTypeToTerminal = new Dictionary<TokenType, GetTerminal>()
    {
      [TokenType.MULTIPLY] = MultiplySymbol.Parse,
      [TokenType.DIVIDE] = DivideSymbol.Parse,   
    };
    public static Production Parse(ref ReadOnlySpan<Token> tokens)
    {
        Term term = new Term();

        Production factor = Factor.Parse(ref tokens);

        term.Children.Add(factor); 

        while(tokens.Length != 0)
        {
            while(tokens[FIRST_TOKEN].Definition == TokenType.WHITESPACE) tokens = tokens.Slice(1); 

            Terminal symbolTerminal = TokenTypeToTerminal!.GetValueOrDefault(tokens[FIRST_TOKEN].Definition, null)?.Invoke(tokens[FIRST_TOKEN])!;

            if(symbolTerminal is null) break; 

            tokens = tokens.Slice(1);

            while(tokens[FIRST_TOKEN].Definition == TokenType.WHITESPACE) tokens = tokens.Slice(1); 

            Production nextFactor = Factor.Parse(ref tokens);
            
            if(nextFactor is null) throw new ArgumentException("Error in CST production for a term with 2 factors");

            term.Children.Add(symbolTerminal);
            term.Children.Add(nextFactor);
        }

        return term; 
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}

public class Sum : Production<Sum>, IParsableProduction
{
    public static Production Parse(ref ReadOnlySpan<Token> tokens)
    {
        Sum sum = new Sum();

        Production term = Term.Parse(ref tokens);
        sum.Children.Add(term);

        return sum;
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}

public class Comparison : Production<Comparison>, IParsableProduction
{
    public static Production Parse(ref ReadOnlySpan<Token> tokens)
    {
        Comparison comparison = new Comparison();

        Production sum = Sum.Parse(ref tokens);
        comparison.Children.Add(sum);

        return comparison;
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}

public class Inversion : Production<Inversion>, IParsableProduction
{
    public static Production Parse(ref ReadOnlySpan<Token> tokens)
    {
        Inversion inversion = new Inversion();

        if(tokens[FIRST_TOKEN].Lexeme == "not")
        {
            throw new NotImplementedException("You have not implemented this yet in inversion");
        }
        else
        {
            Production comparison = Comparison.Parse(ref tokens);
            inversion.Children.Add(comparison);

            return inversion; 
        }
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}

public class Conjunction : Production<Conjunction>, IParsableProduction
{
    public static Production Parse(ref ReadOnlySpan<Token> tokens)
    {
        Conjunction conjunction = new Conjunction();
        Production inversion = Inversion.Parse(ref tokens);
        conjunction.Children.Add(inversion);

        if(tokens.Length == 0) return conjunction;

        if(tokens[FIRST_TOKEN].Lexeme == "and")
        {
             // handle the rest of the parse as many times necessary, maybe use a loop instead
            throw new NotImplementedException("You didn't handle the other case for conjunction");
        }

        return conjunction; 
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}

public class Disjunction : Production<Disjunction>, IParsableProduction
{
    public static Production Parse(ref ReadOnlySpan<Token> tokens)
    {
        Disjunction disjunction = new Disjunction();
        Production conjunction = Conjunction.Parse(ref tokens);

        disjunction.Children.Add(conjunction);

        if(tokens.Length == 0) return disjunction;

        if(tokens[FIRST_TOKEN].Lexeme == "or")
        {
            // handle the rest of the parse as many times necessary, maybe use a loop instead
            throw new NotImplementedException("You didn't handle the other case for disjunction");
        }

        return disjunction; 
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}