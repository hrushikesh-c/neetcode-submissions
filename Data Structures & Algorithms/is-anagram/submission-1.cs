public class Solution {
    public bool IsAnagram(string s, string t) {
        Dictionary<char, int> mapAlphabet = new();

        foreach(char c in s){
            if(!mapAlphabet.ContainsKey(c)) mapAlphabet[c] = 0;
            mapAlphabet[c] += 1;
        }

        foreach(char c in t){
            if(mapAlphabet.ContainsKey(c)) mapAlphabet[c] -= 1;
            else mapAlphabet[c] = 1;
        }

        foreach(char c in mapAlphabet.Keys.ToList()){
            if(mapAlphabet[c] != 0) return false;
        }

        return true;
    }
}
