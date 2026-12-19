public class Solution {
    public bool IsAnagram(string s, string t) {
        string s1= new(s.Order().ToArray());
        string t1 = new(t.Order().ToArray());
        return s1==t1;
    }
}
