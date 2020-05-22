using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace CloseAI
{
    class bot
    {
        static public decimal[,] effect = new decimal[5,9];
        static string[] deletebot = new string[5];
        public static string rasstanovkapolya(int[,] pole,int chetch)
        {
            string vse = "";
            string one = "";
            string dio = "";
            for (int i = 0;i<3;i++)
                for (int j = 0;j<3;j++)
                {
                    if (pole[i,j]==1) one+=Convert.ToString(i*3+j);
                    if (pole[i,j]==2) dio+=Convert.ToString(i*3+j);
                }
            while (one.Length<5)
            {
                one+="0";
            }
            while (dio.Length<4)
            {
                dio+="0";
            }
            vse=one+":"+dio+"|";
            deletebot[chetch]=vse;
            for (int jo = chetch+1;jo<deletebot.Length;jo++)
                deletebot[jo]="x";
            return vse;
        }
        public static void pereras(string[] zapis,int[] hodi,int win,bool itbot)
        {
            udalen();
            int k = 1;
            if (!itbot) k=10;
            if (win==1)
                for (int l = 0;l<hodi.Length;l++)
                    if (hodi[l]!=-1)
                        effect[l,hodi[l]]=effect[l,hodi[l]]+0.01m;

            if (win==0)
                for (int l = 0;l<hodi.Length;l++)
                    if (hodi[l]!=-1)
                        effect[l,hodi[l]]=effect[l,hodi[l]]-0.005m;
            if (win==2)
                for (int l = 0;l<hodi.Length;l++)
                    if (hodi[l]!=-1)
                        effect[l,hodi[l]]=effect[l,hodi[l]]-0.01m;


            StreamWriter effects = new StreamWriter("C:/Abbachio/effect.txt",true);
            for (int l = 0;l<5;l++)
            {
                if (zapis[l]==null) break;
                effects.Write(zapis[l]);

                for (int m = 0;m<9;m++)
                    effects.Write(effect[l,m]+";");
                effects.WriteLine();
            }
            effects.Close();
            

        }
        static public void udalen()
        {
            bool udalili = false;
            FileStream dop = new FileStream("C:/Abbachio/lol/effect.txt",FileMode.Create);
            FileStream fEffect = new FileStream("C:/Abbachio/effect.txt",FileMode.Open);
            StreamReader Oeff = new StreamReader(fEffect);
            StreamWriter dopwr = new StreamWriter(dop);
            string lol;

            while (!Oeff.EndOfStream)
            {
                try
                {
                    lol=Oeff.ReadLine();
                    if (!lol.StartsWith(deletebot[0])&&!lol.StartsWith(deletebot[1])
                        &&!lol.StartsWith(deletebot[2])&&!lol.StartsWith(deletebot[3])
                        &&!lol.StartsWith(deletebot[4]))
                    {
                        dopwr.WriteLine(lol);

                    }
                    else udalili=true;
                }
                catch (NullReferenceException) { }                                           
                
            }
            if (udalili)
            {

                File.Delete("C:/Abbachio/effect.txt");
                File.Move("C:/Abbachio/","C:/Abbachio/lol/effect.txt");

            }
            dopwr.Close();
            dop.Close();
            Oeff.Close();
            fEffect.Close();
            
        }
        public static string poluch(int[,] pole,int nomer)
        {

            String find = rasstanovkapolya(pole,nomer);
            
           
            StreamReader Oeff = new StreamReader(@"C:/Abbachio/effect.txt");

            string[] efemas = new string[9];
            bool onse = true;
            while (!Oeff.EndOfStream)
            {

                string Sefe = Oeff.ReadLine();
                string[] one = Sefe.Split('|');
                if (Sefe.StartsWith(find))
                {
                    onse=false;
                    efemas=one[1].Split(';');
                    for (int i = 0;i<9;i++)
                        effect[nomer,i]=Convert.ToDecimal(efemas[i]);
                }

            }
            if (onse)
                for (int i = 0;i<9;i++) effect[nomer,i]=1;

            Oeff.Close();
            
            return find;
        }

        public static int hod(int[,] pole,int i,out string vse)
        {

            int ej = 0;
            vse=poluch(pole,i);
            decimal max = -12340123471802347;
            if (i==0)
            {
                for (int j = 0;j<9;j++)

                    if (pole[j/3,j%3]==0)
                    {
                        max=effect[i,j];

                    }
                for (int j = 0;j<9;j++)
                    if (effect[i,j]>=max)
                    {
                        if (pole[j/3,j%3]==0)
                        {
                            max=effect[i,j];
                            ej=j;
                        }
                    }
            }
            else
            {
                for (int j = 0;j<9;j++)

                    if (pole[j/3,j%3]==0)
                    {
                        max=effect[i,j];

                    }
                for (int j = 0;j<9;j++)
                    if (effect[i,j]>=max)
                    {
                        if (pole[j/3,j%3]==0)
                        {
                            max=effect[i,j];
                            ej=j;
                        }
                    }
            }
            int k = ej/3;
            int l = ej%3;
            pole[k,l]=1;

            return ej;
        }
    }
}
