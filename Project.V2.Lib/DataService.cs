namespace Project.V2.Lib
{

    public class Shop
    {
        public string num { get; set; }
        public string name { get; set; }
        public string address { get; set; }
        public string phone { get; set; }
        public string money { get; set; }
    }

    public class DataService
    {


        public List<Shop> LoadFromFile(string filepath)
        {
            string filedata = File.ReadAllText(filepath);
            filedata = filedata.Replace('\n', '\r');
            string[] lines = filedata.Split(new char[] { ';', '\r' }, StringSplitOptions.RemoveEmptyEntries);
            List<Shop> list = new List<Shop>();
            for (int i = 0; i <= lines.Length - 5; i += 5)
            {
                list.Add(new Shop
                {
                    num = lines[i],
                    name = lines[i + 1],
                    address = lines[i + 2],
                    phone = lines[i + 3],
                    money = lines[i + 4],
                });
            }
            return list;

        }

    }
}
