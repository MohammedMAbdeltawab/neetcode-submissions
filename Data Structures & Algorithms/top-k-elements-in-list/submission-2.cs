public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        Dictionary<int , int> dic = new Dictionary<int , int>();
	for(int i=0;i<nums.Length;i++){
		if(!dic.ContainsKey(nums[i]))
			dic[nums[i]]=0;
		dic[nums[i]]++;
	}
	PriorityQueue<int,int> pq = new PriorityQueue<int,int>(Comparer<int>.Create((a,b)=>b.CompareTo(a)));
	foreach(var item in dic){
	pq.Enqueue(item.Key,item.Value);
}

int[] ans = new int[k];
for(int i=0;i<k;i++){
ans[i]= pq.Dequeue();
}
	 return ans;

    }
}