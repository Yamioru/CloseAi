using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace CloseAI
{
    class Program
    {
        static void Main(string[] args)
        {
            /*
            FileStream fEffect = new FileStream("C:/Abbachio/effect.txt", FileMode.Create);
            StreamWriter effects = new StreamWriter(fEffect);
            StreamReader efele = new StreamReader(fEffect);
            int i = 0;
            
            
            
            


            i = 0;
            while (i < 255168)
            {
                i++;
                String ele=efele.ReadLine();
                if (ele == "00001:0000:1;1;1;1;1;1;1;1;1")
                    Console.WriteLine("asdas");
            }
            efele.Close();
            fEffect.Close();*/
            // botvspeople();
            //  File.Copy("C:/Abbachio/lol/cheburek.txt","C:/Abbachio/cheburek.txt",true);
            FileStream fEffect = new FileStream("C:/Abbachio/effect.txt",FileMode.Create);
            
            Console.WriteLine("Бот против бота-1\nБотп ротив человека-2");
            string a=Console.ReadLine();
            if(1==Convert.ToInt32(a))
            botvsbot();
            if (2==Convert.ToInt32(a))
                botvspeople();
            Console.ReadLine();
        }
        
      static  void botvsbot()
        {
            int i = 0;
            bool itbot = true;
            int[] wini = new int[3];
            Console.WriteLine("Сколько раундов:");
            string a = Console.ReadLine();

            while (i <Convert.ToInt32(a))
            {
                game.Gamebtovsbot(wini,itbot);
                i++;
                  
            }
            Console.WriteLine("WINO=" + wini[0] + "WINX=" + wini[2] + "NICH=" + wini[1]);
            Console.ReadLine();
        }
    static    void botvspeople()
        {
            int i = 0;
            bool itbot = false;
            int[] wini = new int[3];
            while (i < 10)
            {
                game.Game(itbot);
                i++;
                   Console.WriteLine("____________________");
            }
            Console.WriteLine("WINX=" + wini[0] + "WINO=" + wini[2] + "NICH=" + wini[1]);
            Console.ReadLine();

        }
    }
}
