//city.txt
using System;
using System.IO;

namespace namespace1
{
    class Program
    {
        static void Main()
        {
            //delete the file, if it already exists
            FileInfo f = new FileInfo(@"D:\CSharp\file1.txt");
            if (f.Exists == true)
            {
                f.Delete();
            }
            Directory.CreateDirectory(@"D:\CSharp");
            File.Create(@"D:\CSharp\file1.txt").Close();
            //create the file
            FileStream fs = new FileStream(@"D:\CSharp\file1.txt", FileMode.Create, FileAccess.Write);

            //StreamWriter is aclass it is used to write data to the file
            StreamWriter sw = new StreamWriter(fs);
            sw.WriteLine("Hai");//print the values in the file.
            sw.WriteLine("Hello");
            sw.WriteLine("How are you");
            sw.WriteLine("I am in Hyderabaded.Going to charminar");
            sw.WriteLine("chand and venkat will go to charminar today");
            //close the file
            sw.Close();

            Console.WriteLine("Written");//print the values values
            Console.ReadKey();
        }
    }
}


