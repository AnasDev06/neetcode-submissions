public class Solution
{
    public string Encode(List<string> strs)
    {
        var sb = new System.Text.StringBuilder();

        foreach (string s in strs)
        {
            sb.Append(s.Length);
            sb.Append('#');
            sb.Append(s);
        }

        return sb.ToString();
    }

    public List<string> Decode(string s)
    {
        var result = new List<string>();
        int i = 0;

        while (i < s.Length)
        {
            int j = s.IndexOf('#', i);
            int length = int.Parse(s.Substring(i, j - i));
            result.Add(s.Substring(j + 1, length));
            i = j + 1 + length;
        }

        return result;
    }
}