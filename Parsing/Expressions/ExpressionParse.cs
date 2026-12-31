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
    public static Production Parse(TokenStream tokenStream)
    {
        Atom atom = new Atom(); 

        TokenType currentTokenType = tokenStream.Peek().Definition; 

        if(currentTokenType == TokenType.NUMBER)
        {
            atom.Children.Add(Int.Parse(tokenStream));
        }
        else if(currentTokenType == TokenType.VARIABLE)
        {
            atom.Children.Add(Variable.Parse(tokenStream));
        }
        else
        {
            Terminal atomTerminal = tokenStream.Expect(tokenStream.Peek().Definition, "to finish the statement in atom");
            atom.Children.Add(atomTerminal);
        }

        return atom; 
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}

public class Primary : Production<Primary>, IParsableProduction
{
    public static Production Parse(TokenStream tokenStream)
    {
        Primary primary = new Primary();

        Production atom = Atom.Parse(tokenStream);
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
    public static Production Parse(TokenStream tokenStream)
    {
        Power power = new Power();

        Production primary = Primary.Parse(tokenStream);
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
    public static Production Parse(TokenStream tokenStream)
    {
        Factor factor = new Factor();

        if(tokenStream.Peek().Lexeme == "-")
        {
            throw new  NotImplementedException("You haven't done this case yet in factor");
        }
        else
        {
            Production power = Power.Parse(tokenStream);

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
    public static Production Parse(TokenStream tokenStream)
    {
        Term term = new Term();

        Production factor = Factor.Parse(tokenStream);

        term.Children.Add(factor); 

        while(!tokenStream.Check(TokenType.EOF))
        {
            TokenType tokenType = tokenStream.Peek().Definition;
            if(tokenType != TokenType.MULTIPLY && tokenType != TokenType.DIVIDE) break;

            Terminal symbolTerminal = tokenStream.Expect(tokenType, "to make an expression"); 

            Production nextFactor = Factor.Parse(tokenStream);
            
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

public class CompareOp : Production<CompareOp>, IParsableProduction
{
    public static Production Parse(TokenStream tokenStream)
    {
        CompareOp compareOp = new CompareOp();

        compareOp.Children.Add(tokenStream.Expect(tokenStream.Peek().Definition, "for a valid comparison operator"));

        return compareOp; 
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}

public class Sum : Production<Sum>, IParsableProduction
{
    public static Production Parse(TokenStream tokenStream)
    {
        Sum sum = new Sum();

        Production term = Term.Parse(tokenStream);
        sum.Children.Add(term);

        if(tokenStream.Peek().Definition == TokenType.ADD || tokenStream.Peek().Definition == TokenType.SUBTRACT)
        {
            Terminal symbolTerminal = tokenStream.Expect(tokenStream.Peek().Definition, "to make a summation statement");
            Production secondTerm = Term.Parse(tokenStream);

            sum.Children.Add(symbolTerminal);
            sum.Children.Add(secondTerm);
        }

        return sum;
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}

public class Comparison : Production<Comparison>, IParsableProduction
{
    public static Production Parse(TokenStream tokenStream)
    {
        Comparison comparison = new Comparison();

        Production sum = Sum.Parse(tokenStream);
        comparison.Children.Add(sum);

        if(!(tokenStream.Peek().Definition == TokenType.EQUALSEQUALS)) return comparison; 

        comparison.Children.Add(CompareOp.Parse(tokenStream));
        comparison.Children.Add(Sum.Parse(tokenStream));

        return comparison;
    }

    public override ASTNode? ToAST()
    {
        throw new NotImplementedException();
    }
}

public class Inversion : Production<Inversion>, IParsableProduction
{
    public static Production Parse(TokenStream tokenStream)
    {
        Inversion inversion = new Inversion();

        if(tokenStream.Peek().Lexeme == "not")
        {
            throw new NotImplementedException("You have not implemented this yet in inversion");
        }
        else
        {
            Production comparison = Comparison.Parse(tokenStream);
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
    public static Production Parse(TokenStream tokenStream)
    {
        Conjunction conjunction = new Conjunction();
        Production inversion = Inversion.Parse(tokenStream);
        conjunction.Children.Add(inversion);

        if(tokenStream.Check(TokenType.EOF)) return conjunction;

        if(tokenStream.Peek().Lexeme == "and")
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
    public static Production Parse(TokenStream tokenStream)
    {
        Disjunction disjunction = new Disjunction();
        Production conjunction = Conjunction.Parse(tokenStream);

        disjunction.Children.Add(conjunction);

        if(tokenStream.Check(TokenType.EOF)) return disjunction;

        if(tokenStream.Peek().Lexeme == "or")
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