public class Solution {
    public bool hasDuplicate(int[] nums) {
        HashSet<int> st = new HashSet<int>();
        st.UnionWith(nums);
        return st.Count<nums.Length;
    }
}