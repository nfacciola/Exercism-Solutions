using System.Text;

public static class Identifier
{

    public static bool IsLowerGreek(char c)
    {
        return char.IsLower(c) && c >= '\u0370' && c <= '\u03FF';
    }
    
    public static string Clean(string identifier)
    {
        if(string.IsNullOrEmpty(identifier)){return identifier;}
        
        string cid = identifier.Replace(' ', '_').Replace("\0", "CTRL");

        var result = new StringBuilder(cid.Length);
        bool capitalizeNext = false;

        foreach (char c in cid)
        {
            if((char.IsLetter(c) || c == '_' || c == '-') && !Identifier.IsLowerGreek(c))
            {
                if (c == '-')
                {
                    if (result.Length > 0)
                        capitalizeNext = true;
                }
                else if (capitalizeNext)
                {
                    result.Append(char.ToUpperInvariant(c));
                    capitalizeNext = false;
                }
                else
                {
                    result.Append(c);
                }
            }
        }
        
        return result.ToString();
    }
}
