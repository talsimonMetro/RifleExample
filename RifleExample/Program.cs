namespace RifleExample
{
	using System;


	public class Rifle
	{
		//תכונות
		private string rifleType;
		private int bullets;

		//פעולה בונה
		public Rifle(string rifleType)
		{
			this.rifleType = rifleType;
			if (rifleType == "negev")
				bullets = 100;
			else
				bullets = 60;
		}
		//getters
		public string GetRifleType()
		{
			return rifleType;
		}
		public int GetBullets()
		{
			return bullets;
		}
		//פעולות של עצם
		public bool Shoot()
		{
			if (bullets > 0)
			{
				bullets--;
				return true;
			}
			else
				return false;
		}
		public void reload()
		{
			if (rifleType == "negev")
				bullets = 100;
			else
				bullets = 60;

		}
		//פעולה מתארת
		public override string ToString()
		{
			return $"Type:{rifleType} bullets={bullets}";
		}

	}


	public class Program
	{



		public static void Main()
		{

			Rifle r = new Rifle("negev");
			Rifle r2 = new Rifle("Galil");
			Console.WriteLine(r2.GetRifleType());
			Console.WriteLine(r.GetBullets());
			for (int i = 0; i < 10; i++)
				r.Shoot();
			Console.WriteLine(r.GetBullets());
			r.reload();
			Console.WriteLine(r2);
			Console.WriteLine(r);

			int a = 8;
			string name = "talsi";
			double number = 8.4;
			char ch = '#';
			bool isValid = true;
			Console.WriteLine($"Hello {a} world");
		}
	}
}
