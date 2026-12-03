public class Solution {
    public bool IsPalindrome(int x) {
    if(x<0)return false;
    int target=x;
    int result=0;
    while(x>0){
      result=(x%10)+(result*10);
      x/=10;
    }
    return target==result?true:false;
    }
}