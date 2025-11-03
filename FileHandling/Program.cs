namespace FileHandling
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*DriveInfo[] d=DriveInfo.GetDrives();

            foreach (DriveInfo d2 in d)
            {
                Console.WriteLine(d2.Name);
            }

            DirectoryInfo dir = new DirectoryInfo(@"C:\");
            DirectoryInfo[] dirs = dir.GetDirectories();
            
            foreach (DirectoryInfo dr in dirs)
            {
                Console.WriteLine(dr.Name);
            }

            FileInfo[] files = dir.GetFiles();
            foreach (FileInfo file in files)
            {
                Console.WriteLine(file.Name);
            }*/
            /*
            //Write
             FileStream fs = new FileStream(@"c:\Demos\myfile.txt", FileMode.Append);
            StreamWriter sw=new StreamWriter(fs);
            sw.WriteLine("Hello KPMG");
            sw.Close(); 
            fs.Close();
            Console.WriteLine("Done");
            */

            /*
            //Read
            FileStream? fs = null;
            StreamReader? sr = null;
            try
            {
                fs = new FileStream(@"c:\Demos\myfile.txt", FileMode.Open);
                sr = new StreamReader(fs);
                string? line = sr.ReadLine();
                while (line != null)
                {
                    Console.WriteLine(line);
                    line = sr.ReadLine();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                if (sr != null)
                    sr.Close();
                if (fs != null)
                    fs.Close();
            }
            */

            //File.WriteAllText(@"c:\Demos\myfile2.txt", "Simple File Demo");
            //Console.WriteLine("Done");

            string content = File.ReadAllText(@"c:\Demos\myfile2.txt");
            Console.WriteLine(content);
        }
    }
}
