using System;
using System.IO;
using prjClone;

class Program
{
	static void ShowHelp()
	{
		string str = "prjClone\r\n";
		Console.WriteLine(str);
	}
	// STAThread属性を追加(MessageBox使用に必要)
	[STAThread]
	static void Main(string[] args)
	{
		System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

		if (args.Length != 2)
		{
			ShowHelp();
			return;
		}
		ProjectClone pc = new ProjectClone();
		pc.TargetDir = args[0];
		pc.NewDirName = args[1];
		if (pc.ExecuteClone())
		{

		}
		else
		{
			Console.WriteLine("Error: Invalid path.");
		}
	}

}