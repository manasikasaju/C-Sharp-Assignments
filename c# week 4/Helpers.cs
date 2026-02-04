namespace LibraryManagementExtended.Utils
{
    public static class Helpers
    {
        public static string GetInput(string prompt)
        {
            Console.Write(prompt);
            return Console.ReadLine();
        }
    }
}
