public class Solution {
    public string LongestCommonPrefix(string[] strs) {
        Array.Sort(strs);
        int len=strs.Length-1;
        int i=0;
        string s="";
        while(strs[0].Length>i){
            if(strs[0][i]==strs[len][i])
            s+=strs[0][i];
            else
              break;
            i++;
        }
        return s;
    }
}