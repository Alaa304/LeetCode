public class Solution {
    public int[] TwoSum(int[] nums, int target) {
 Dictionary<int,int>map=new Dictionary<int, int>();
 for(int i=0;i<nums.Length;i++){
    int complet=target-nums[i];
    if(map.ContainsKey(complet)){
        return new int []{map[complet],i};
    }
    map[nums[i]]=i;
 }return new int [0];
}}