public class Solution {

    string delim = "ThisIsAVerySecrectKey";

    public string Encode(IList<string> strs) 
    {
        string EncodeString = "";
        for (int i = 0 ; i < strs.Count ; i++)
        {
            EncodeString += strs[i]+delim;
        }
        return EncodeString ;
        
    }

    public List<string> Decode(string s) 

    {
        List <string> result = new List<string>();
        int start = 0 ;
        int index = 0 ;

        while ((index = s.IndexOf(delim, start)) != -1)
        {
            // Extract the word BEFORE the delimiter
            string word = s.Substring(start, index - start);
            
                result.Add(word);

            // Jump past the delimiter using its length
            start = index + delim.Length;
        }

        // Grab any remaining word AFTER the last delimiter
        if (start < s.Length)
        {
            result.Add(s.Substring(start));
        }
                
               return result;
    }    
}
