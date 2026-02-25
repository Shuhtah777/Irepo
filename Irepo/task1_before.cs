using System.Text.RegularExpressions;

public class Repo
{
    public List<string> GetData()
    {
        return new List<string> { "item1", "item2", "item3" };
    }
}

public class Analyzer
{
    public List<Finding> Run(string input)
    {
        var findings = new List<Finding>();
        if (input.Length < 5)
            findings.Add(new Finding("MinLength", "Too short"));
        if (Regex.IsMatch(input, @"\d"))
            findings.Add(new Finding("NoDigits", "Contains digits"));
        return findings;
    }
}

public class Finding
{
    private string v1;
    private string v2;

    public Finding(string v1, string v2)
    {
        this.v1 = v1;
        this.v2 = v2;
    }
}