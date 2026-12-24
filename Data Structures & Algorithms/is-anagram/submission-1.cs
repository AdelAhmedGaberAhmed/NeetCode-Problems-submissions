public class Solution {
    public bool IsAnagram(string s, string t)
    {
        if (s.Length != t.Length) return false; 

        char[] charsS = s.ToCharArray();
        Array.Sort(charsS);

        char[] charsT = t.ToCharArray();
        Array.Sort(charsT);

        return charsS.SequenceEqual(charsT);

    }
}
