using System;

public class NthSeries {
	
	public static string seriesSum (int n) {
    if (n == 0) {
      return "0.00";
    }
    double sum = 1.00;
    double denom = 1;
    for (int i = 0; i < n - 1; i++) {
      denom += 3.00;
      sum = sum + 1.00/(denom);
      Console.WriteLine(1/denom);
    }
    string returnString = Math.Round(sum,2).ToString();
    switch (returnString.Length) {
      case 3:
        return returnString + "0";
      case 1:
        return returnString + ".00";
      default:
          return returnString;
    }
	}
}
