namespace pdbtest
{    
    internal class Program
    {
        static void Main(string[] args)
        {
            byte[] data = File.ReadAllBytes(args[0]);
            PDB pdb = new PDB(data);
        }
    }
}
