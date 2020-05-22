using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CloseAI
{
    class game
    {



        public static int Game(bool itbot)
        {
            int[,] pole = new int[3,3];
            for (int k = 0;k<3;k++)
                for (int l = 0;l<3;l++)
                    pole[k,l]=0;

            int i = 0;
            int[] hodi = new int[5];
            for (int j = 0;j<5;j++) hodi[j]=-1;
            string[] zapis = new string[5];
            do
            {
               
                hodi[i]=bot.hod(pole,i,out zapis[i]);
                if (uslovie(pole)!=4)
                {
                    for (int k = 0;k<3;k++)
                    {
                        for (int l = 0;l<3;l++)
                            Console.Write(pole[k,l]);
                        Console.WriteLine();
                    }
                    break;
                }
                for (int k = 0;k<3;k++)
                {
                    for (int l = 0;l<3;l++)
                        Console.Write(pole[k,l]);
                    Console.WriteLine();
                }
                Console.WriteLine();
                string vvod = Console.ReadLine();
                pole[Convert.ToInt32(vvod)/3,Convert.ToInt32(vvod)%3]=2;

                i++;
            }
            while (uslovie(pole)==4);
            if (uslovie(pole)==0)
            {   
                bot.pereras(zapis,hodi,1,itbot);
                return 0;
            }
            if (uslovie(pole)==3)
            {
                bot.pereras(zapis,hodi,0,itbot);
                return 0;
            }
            if (uslovie(pole)==1)
            {
                bot.pereras(zapis,hodi,2,itbot);
                return 0;
            }
            return 0;
        }

        public static int Gamebtovsbot(int[] wini,bool itbot)
        {
            
            int[,] pole = new int[3,3];
            for (int k = 0;k<3;k++)
                for (int l = 0;l<3;l++)
                    pole[k,l]=0;

            int i = 0;
            int[] hodi = new int[5];
            int[] hodiNULL = new int[4];
            for (int j = 0;j<5;j++) hodi[j]=-1;
            for (int j = 0;j<4;j++) hodiNULL[j]=-1;
            string[] zapis = new string[5];
            string[] zapisNULL = new string[4];

            do
            {
                hodi[i]=bot.hod(pole,i,out zapis[i]);
                if (uslovie(pole)!=4)
                {/*
                    for (int k = 0;k<3;k++)
                    {
                        for (int l = 0;l<3;l++)
                            Console.Write(pole[k,l]);
                        Console.WriteLine();
                    }*/
                    break;
                }
                
                hodiNULL[i]=NULLbot.hod(pole,i, out zapisNULL[i]);
                /*
                for (int k = 0;k<3;k++)
                {
                    for (int l = 0;l<3;l++)
                        Console.Write(pole[k,l]);
                    Console.WriteLine();
                }

                Console.WriteLine();
                */
                i++;
            }
            while (uslovie(pole)==4);
            if (uslovie(pole)==0)
            {
                bot.pereras(zapis,hodi,1,itbot);
                NULLbot.pereras(zapisNULL,hodiNULL,2,itbot);
                wini[2]+=1;
                return 0;
            }
            if (uslovie(pole)==3)
            {
                NULLbot.pereras(zapisNULL,hodiNULL,0,itbot);
                bot.pereras(zapis,hodi,0,itbot);
                wini[1]+=1;
                return 0;
            }
            if (uslovie(pole)==1)
            {
                bot.pereras(zapis,hodi,2,itbot);
                NULLbot.pereras(zapisNULL,hodiNULL,1,itbot);
                wini[0]+=1;
                return 0;
            }

            return 0;

        }

        public static int uslovie(int[,] pole)
        {

            if (pole[0,0]==pole[0,1]&&pole[0,1]==pole[0,2]&&pole[0,0]!=0)
            {
                if (pole[0,0]==1) return 0;
                if (pole[0,0]==2) return 1;

            }
            if (pole[2,0]==pole[2,1]&&pole[2,1]==pole[2,2]&&pole[2,0]!=0)
            {
                if (pole[2,0]==1) return 0;
                if (pole[2,0]==2) return 1;

            }
            if (pole[0,0]==pole[1,0]&&pole[1,0]==pole[2,0]&&pole[0,0]!=0)
            {
                if (pole[0,0]==1) return 0;
                if (pole[0,0]==2) return 1;

            }
            if (pole[0,2]==pole[1,2]&&pole[1,2]==pole[2,2]&&pole[0,2]!=0)
            {
                if (pole[0,2]==1) return 0;
                if (pole[0,2]==2) return 1;

            }
            //середина
            if (pole[0,1]==pole[1,1]&&pole[1,1]==pole[2,1]&&pole[0,1]!=0)
            {
                if (pole[0,1]==1) return 0;
                if (pole[0,1]==2) return 1;


            }
            if (pole[1,0]==pole[1,1]&&pole[1,1]==pole[1,2]&&pole[1,0]!=0)
            {
                if (pole[1,0]==1) return 0;
                if (pole[1,0]==2) return 1;


            }
            //диагональ
            if (pole[0,0]==pole[1,1]&&pole[1,1]==pole[2,2]&&pole[0,0]!=0)
            {
                if (pole[0,0]==1) return 0;
                if (pole[0,0]==2) return 1;

            }
            //диагональ
            if (pole[0,2]==pole[1,1]&&pole[1,1]==pole[2,0]&&pole[0,2]!=0)
            {
                if (pole[0,2]==1) return 0;
                if (pole[0,2]==2) return 1;

            }
            foreach (var a in pole)
            {
                if (a==0) return 4;
            }
            return 3;
        }
    }
}
