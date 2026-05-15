// У файлі міститься перелік поштових адрес E-mail.txt. Визначити кількість адрес
// у кожному домені (@gmail.com, @ukr.net, ...) та зберегти у файл Stat.txt
// згруповані адреси за доменами. Файл E-mail.txt потрібно скопіювати на D:\

namespace Task8
{
    internal class Program
    {
        const string fileIn = @"D:\E-mail.txt";
        const string fileOut = @"D:\Result.txt";

        static void Main(string[] args)
        {
            var list = new List<string>();
            using (var reader = new StreamReader(fileIn))
            {
                while (!reader.EndOfStream)
                {
                    list.Add(reader.ReadLine());
                }
            }
            var dic = new Dictionary<string, List<string>>();
            for (int i = 0; i < list.Count; i++)
            {
                var str = list[i];
                var words = str.Split('@');
                if (!dic.ContainsKey(words[1]))
                {
                    dic.Add(words[1], new List<string>());
                }
                dic[words[1]].Add(str);
            }

            var keys = dic.Keys.ToList();
            keys.Sort();

            using (var writer = new StreamWriter(fileOut))
            {
                foreach (var key in keys)
                {
                    writer.WriteLine($"{key} [{dic[key].Count}]");
                    foreach (var email in dic[key])
                    {
                        writer.WriteLine($"\t{email}");
                    }
                }
            }
        }
    }
}
