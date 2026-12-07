using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace helloworld
{
	internal class Program
	{
		static void Main(string[] args)
		{
			Console.WriteLine("Helló világ");
			string satobbi; // deklaráció : string = karakterlánc, karakterek sorozata. Lényegében egy szöveg.

			/* ez egy hosszabb komment
			 * még itt is tart
			 * itt a vége */

			satobbi = Console.ReadLine();  // = jel azt jelenti, hogy LEGYEN egyenlő. 

			Console.WriteLine("Ezt mondtad: " + satobbi);

			int n; // deklaráció
			n = 23; // értékadás
			int m = 34; // deklaráció értékadással -- többségében így fogunk ám eljárni.

			Console.Write("szám1 = ");
			string valasz1 = Console.ReadLine();
			int szam1 = int.Parse(valasz1); // ez számmá alakítja a szöveget, amennyiben az lehetséges! Ha nem lehetséges, akkor a programod szörnyű halált hal...
			Console.Write("szám2 = ");
			string valasz2 = Console.ReadLine();
			int szam2 = int.Parse(valasz2);
			int eredmeny = szam1 + szam2;
			Console.WriteLine("összeadtam a két számot, amit adtál: " + eredmeny);


			
		}
	}
}
