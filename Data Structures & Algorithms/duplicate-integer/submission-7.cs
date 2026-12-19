public class Solution {
    public bool hasDuplicate(int[] nums) {
        HashSet<int> st = new(nums);
        return st.Count<nums.Length;
    }
}