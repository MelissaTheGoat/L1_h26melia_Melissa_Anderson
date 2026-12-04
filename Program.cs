namespace GIK299_L1_h26melia;

class Program
{
    static void Main(string[] args)
    {
        bool korProgram = true;
        
        while (korProgram) 
        {
        
        Console.WriteLine("Vill du räkna Wind chill-faktor?");
        Console.WriteLine("Skriv 1 eller 2");
        Console.WriteLine("1: Ja");
        Console.WriteLine("2: Nej");
        
        string answer = (Console.ReadLine());
        
        
        switch (answer)
        {
            case "1":

                Console.WriteLine("Ange utetemperatur");

                double T = double.Parse(Console.ReadLine());

                Console.WriteLine("Ska du ange vindhastighet i km/h eller m/s?");
                string enhet = Console.ReadLine().ToLower();

                Console.WriteLine("Ange vindhastighet");

                double V = double.Parse(Console.ReadLine()); 
                
                /* en if-sats om personen skrev m/s eller m i konsolen*/
                if (enhet == "m/s" || enhet == "m")
                {
                    V = V * 3.6;
                }
                
                double WCT = 13.12 + 0.6215 * T - 11.37 * Math.Pow(V, 0.16) + 0.3965 * T * Math.Pow(V, 0.16);

                Console.WriteLine("Wind chill-faktorn är " + WCT.ToString("F1") + " grader");
            /* jag körde debuggern och kunde se värden i variablerna och hur den ändrades efter if-satsen*/
                
                /* detta är en if-else-kedja som printar hur kallt det är enligt värden*/
                if (WCT > -25)
                {
                    Console.WriteLine("Kallt!");
                }
                else if (WCT > -35) 
                {
                    Console.WriteLine("mycket kallt!");
                }
                else if (WCT > -60) 
                {
                    Console.WriteLine("risk för frostskada"); 
                }
                else
                {
                    Console.WriteLine("Stor risk för frostskada");
                }
                
                
                break; 
            
            
            case "2":
                korProgram = false; 
                Console.WriteLine("Okej! Avslutar programmet...Hejdå!");
                break;
            
            default: 
                Console.WriteLine("invalid svar...skriv 1 eller 2");
                break;
            
        }

        }



    }
}