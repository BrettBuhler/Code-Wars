namespace myjinxin
{
    using System;
    
    public class Kata
    {
        public string ReverseLetter(string str){
          string reversedString = "";
          for (int i = str.Length - 1; i >= 0;i--){
            if (Char.IsLetter(str[i])){
              reversedString += str[i]; 
            }
          }
          return reversedString;
        }
    }
}
