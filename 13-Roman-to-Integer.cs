public class Solution {
    public int RomanToInt(string s) {
        Dictionary<char ,int> trans=new Dictionary<char,int>();
        trans.Add('I',1);
        trans.Add('V',5);
        trans.Add('X',10);
        trans.Add('L',50);
        trans.Add('C',100);
        trans.Add('D',500);
        trans.Add('M',1000);
        int result=0;
        for(int i=0;i<s.Length;i++){
            if(i < s.Length - 1 &&trans[s[i]]<trans[s[i+1]]){
                result-=trans[s[i]];
            }else{
            result+=trans[s[i]];
        }}
return result;

    }
}