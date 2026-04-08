class Calculator
{
	static void Main(string[] args)
	{
		int a = 10;
		int b = 6;
		
		Console.WrieLine("Hasil Penambahan : {0} + {1} = {2}", a, b, Penambahan(a, b));
		Console.WrieLine("Hasil Penambahan : {0} - {1} = {2}", a, b, Pengurangan(a, b));
		
		Console.WrieLine("\nTekan Sembarangan key Untuk Keluar");
		Console.ReadKey();
	}
	{
		static int Penambahan(int a, int b)
		{
			return a+b;
		}
		static int Pengurangan(int a, int b)
		{
			return a - b;
		}
	}
}