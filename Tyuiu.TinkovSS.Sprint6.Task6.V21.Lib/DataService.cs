using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.TinkovSS.Sprint6.Task6.V21.Lib
{
    public class DataService : ISprint6Task6V21
    {
        public string CollectTextFromFile(string path)
        {
            string text = File.ReadAllText(path);
            string[] words = text.Split(new char[] { ' ', '\n', '\r', '\t', ',', '.', ';', ':', '!', '?' },
                StringSplitOptions.RemoveEmptyEntries);

            string res = "";
            foreach (string word in words)
            {
                if (word.ToLower().Contains('g'))
                {
                    res += word + " ";
                }
            }
            return res.Trim();
        }
    }
}