public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        Dictionary<string,IList<string>> dic=new Dictionary<string,IList<string>>();
        foreach(var str in strs){
            string tmp=new string(str.Order().ToArray());
            if(!dic.ContainsKey(tmp))
                dic[tmp]=new List<string>();
            dic[tmp].Add(str);
        }
        List<List<string>> ans = new List<List<string>>();
        foreach(var item in dic){
            ans.Add(item.Value.ToList());
        }
        return ans;
    }
}
