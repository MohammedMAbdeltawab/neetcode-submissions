public class Solution {
    public int[] DailyTemperatures(int[] temperatures) {
        int n = temperatures.Length;
        int[] res = new int[n];
        Stack<(int val,int idx)> st = new Stack<(int val,int idx)>();

        for(int i=0;i<n;i++){
            int curr= temperatures[i];
            while(st.Count>0 && curr > st.Peek().val){
                var popped = st.Pop();
                res[popped.idx]=i - popped.idx;
            }
            st.Push((curr,i));
        }
        return res;
    }
}
