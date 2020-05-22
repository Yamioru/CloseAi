using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace CloseAI
{
    class NULLbot : bot
    {
        static public decimal[,] effect = new decimal[4,9];
        static string[] deletebotNULL = new string[4];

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
            deletebotNULL[chetch]=vse;
            for (int jo = chetch+1;jo<deletebotNULL.Length;jo++)
                deletebotNULL[jo]="x";
            return vse;
        }
        static public void udalen()
        {
            bool udalili = false;
            FileStream dop = new FileStream("C:/Abbachio/lol/effectNULL.txt",FileMode.Create);
            FileStream fEffect = new FileStream("C:/Abbachio/effectNULL.txt",FileMode.Open);
            StreamReader Oeff = new StreamReader(fEffect);
            StreamWriter dopwr = new StreamWriter(dop);
            

            string lol;

            while (!Oeff.EndOfStream)
            {
                try
                {
                    lol=Oeff.ReadLine();
                    if (!lol.StartsWith(deletebotNULL[0])&&!lol.StartsWith(deletebotNULL[1])
                        &&!lol.StartsWith(deletebotNULL[2])&&!lol.StartsWith(deletebotNULL[3]))
                    {
                        dopwr.WriteLine(lol);

                    }
                    else udalili=true;
                }
                catch (NullReferenceException) { }

            }

            dopwr.Close();
            dop.Close();
            fEffect.Close();
            Oeff.Close();
            if (udalili) File.Copy("C:/Abbachio/lol/effectNULL.txt","C:/Abbachio/effectNULL.txt",true);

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


            StreamWriter effects = new StreamWriter("C:/Abbachio/effectNULL.txt",true);
            for (int l = 0;l<4;l++)
            {
                if (zapis[l]==null) break;
                effects.Write(zapis[l]);
                for (int m = 0;m<9;m++)
                    effects.Write(effect[l,m]+";");
                effects.WriteLine();
            }
            effects.Close();


        }
        public static string poluch(int[,] pole,int nomer)
        {
            String find = rasstanovkapolya(pole,nomer);
            FileStream fEffect = new FileStream("C:/Abbachio/effectNULL.txt",FileMode.Open);
            StreamReader Oeff = new StreamReader(fEffect);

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
            fEffect.Close();
            return find;
        }

        public static int hod(int[,] pole,int i,out string vse)
        {
            int ej = 0;
           vse=poluch(pole,i);
            decimal max = -14234324343232;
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
            int k = ej/3;
            int l = ej%3;
        //    if (pole[4/3,4%3]==0)
          //      pole[4/3,4%3]=2;
         //   else
                pole[k,l]=2;

            return ej;
        }

    }
}
