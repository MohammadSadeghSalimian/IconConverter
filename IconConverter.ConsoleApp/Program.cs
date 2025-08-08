namespace IconConverter.ConsoleApp
{
    public class Program
    {
        public static void Main()
        {
            string inputFile = @"C:\Users\msal550\OneDrive - The University of Auckland\Documents\Png files\xbox.png";
            string outputFile = Path.Combine(Path.GetDirectoryName(inputFile), "Icon for movie manager.ico");
            List<int> iconSizes = new List<int> { 128, 48, 64, 96, 128, 256 };

            IconConverter.ConvertPngToIco(inputFile, outputFile, iconSizes);
        }
    }
}
