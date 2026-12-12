using System.Diagnostics.Contracts;

namespace inventory_stacks;

public class Program
{
    public class ItemStack
    {
        public string Item { get; }
        public int Count { get; private set; }

        public ItemStack(string name, int count)
        {
            if (count <= 0) throw new ArgumentException("Ошибка: количество предметов должно быть больше нуля!");
            Item = name;
            Count = count;
        }

        public static ItemStack operator +(ItemStack a, ItemStack b)
        {
            if (a.Item != b.Item) throw new ArgumentException("Ошибка: нельзя складывать разные предметы!");
            else return new ItemStack(a.Item, a.Count + b.Count);
        }

        public static ItemStack operator /(ItemStack a, int parts)
        {
            if (parts <= 0) throw new ArgumentException("Ошибка: количество новых стопок должно быть больше нуля!");
            if (a.Count % parts != 0) return new ItemStack(a.Item, (a.Count / parts) + 1);
            else return new ItemStack(a.Item, a.Count / parts);
        }

        public static bool operator ==(ItemStack a, ItemStack b)
        {
            return (a.Item == b.Item && a.Count == b.Count);
        }

        public static bool operator !=(ItemStack a, ItemStack b)
        {
            return !(a == b);
        }
        
        public static bool operator >(ItemStack a, ItemStack b)
        {
            return a.Count > b.Count;
        }

        public static bool operator <(ItemStack a, ItemStack b)
        {
            return a.Count < b.Count;
        }

        public static List<ItemStack> LoadFromFile(string path)
        {
            string[] file = File.ReadAllLines(path);
            List<ItemStack> list = new List<ItemStack>();
            foreach (string line in file)
            {
                string[] temp = line.Split("|");
                ItemStack item = new ItemStack(temp[0], int.Parse(temp[1]));
                list.Add(item);
            }

            return list;
        }

        public void AddStack(List<ItemStack> list, string name, int count)
        {
            ItemStack item = new ItemStack(name, count);
            list.Add(item);
        }

        public static void MergeStacks(List<ItemStack> list, ItemStack a, ItemStack b)
        {
            if (a == b) throw new ArgumentException("Ошибка: нельзя объединить стопку с самой собой!");
            if (a.Item != b.Item) throw new ArgumentException("Ошибка: нельзя объединить стопки разных предметов!");
            list.Add(a + b);
            list.Remove(a);
            list.Remove(b);
        }

        public static void SplitStack(List<ItemStack> list, ItemStack a, int parts)
        {
            if (parts <= 0) throw new ArgumentException("Ошибка: число частей должно быть положительным числом!");
            list.Remove(a);
            if (a.Count % parts == 0)
            {
                for (int i = 1; i <= parts; i++)
                {
                    list.Add(a / parts);
                }
            }
            else
            {
                int mod = (a.Count % parts) + (a.Count / parts);
                ItemStack temp = new ItemStack(a.Item, mod);
                list.Add(temp);
                ItemStack another = new ItemStack(a.Item, a.Count - mod);
                for (int i = 1; i <= parts - 1; i++)
                {
                    list.Add(another / (parts - 1));
                }
            }
        }

        public static void CompareStacks(ItemStack a, ItemStack b)
        {
            if (a > b) Console.WriteLine($"Стопка {a.Item}|{a.Count} больше");
            if (b > a) Console.WriteLine($"Стопка {b.Item}|{b.Count} больше");
            if (a.Count == b.Count) Console.WriteLine("Стопки равны по количеству элементов");
        }

        public static void ShowStacks(List<ItemStack> list)
        {
            foreach (ItemStack line in list)
            {
                Console.WriteLine(line.Item + "|" + line.Count);
            }
        }
        
    }

    public static void Main()
    {
        List<ItemStack> inventory = ItemStack.LoadFromFile("stacks.txt");
        while (true)
        {
            Console.Clear();
            Console.WriteLine("==================================");
            Console.WriteLine("      УПРАВЛЕНИЕ ИНВЕНТАРЕМ       ");
            Console.WriteLine("==================================");
            Console.WriteLine("1 - Создать стопку");
            Console.WriteLine("2 - Объединить стопки");
            Console.WriteLine("3 - Разделить стопку");
            Console.WriteLine("4 - Сравнить стопки");
            Console.WriteLine("5 - Показать все стопки");
            Console.WriteLine("0 - Выход");
            Console.WriteLine("==================================");
            Console.Write("Выберите действие: ");

            string choise = Console.ReadLine();

            switch (choise)
            {
                case "1":
                    Console.Clear();
                    Console.Write("Введите название предмета: ");
                    string name = Console.ReadLine();
                    Console.Write("Введите количество: ");
                    string temp_count = Console.ReadLine();
                    try
                    {
                        int count = int.Parse(temp_count);
                        ItemStack item = new ItemStack(name, count);
                        inventory.Add(item);
                        Console.Write("Успешно! Нажмите любую кнопку для выхода в меню: ");
                        Console.ReadKey();
                        break;
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine("Ошибка: количество должно быть числом больше нуля!");
                        Console.Write("Нажмите любую кнопку для выхода в меню: ");
                        Console.ReadKey();
                        break;
                    }

                case "2":
                    try
                    {
                        Console.Clear();
                        Console.Write("Введите порядковый номер первой стопки: ");
                        string temp_num1 = Console.ReadLine();
                        Console.Write("Введите порядковый номер второй стопки: ");
                        string temp_num2 = Console.ReadLine();
                        try
                        {
                            int num1_test = int.Parse(temp_num1);
                            int num2_test = int.Parse(temp_num2);
                        }
                        catch (Exception e)
                        {
                            Console.WriteLine("Ошибка: номера стопок должны быть числами!");
                            Console.Write("Нажмите любую кнопку для выхода в меню: ");
                            Console.ReadKey();
                            break;
                        }
                        int num1 = int.Parse(temp_num1);
                        int num2 = int.Parse(temp_num2);
                        if ((num1 > (inventory.Count) || num2 > (inventory.Count)) || (num1 <= 0 || num2 <= 0))
                        {
                            Console.WriteLine("Ошибка: взят несуществующий номер стопки!");
                            Console.Write("Нажмите любую кнопку для выхода в меню: ");
                            Console.WriteLine(inventory.Count);
                            Console.ReadKey();
                            break;
                        }
                        ItemStack.MergeStacks(inventory, inventory[num1 - 1], inventory[num2 - 1]);
                        Console.Write("Успешно! Нажмите любую кнопку для выхода в меню: ");
                        Console.ReadKey();
                        break;
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine(e.Message);
                        Console.Write("Нажмите любую кнопку для выхода в меню: ");
                        Console.ReadKey();
                        break;
                    }
                    
                
                case "3":
                    Console.Clear();
                    Console.Write("Введите порядковый номер стопки, которую хотите разделить: ");
                    string temp_num3 = Console.ReadLine();
                    try
                    {
                        int num3_test = int.Parse(temp_num3);
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine("Ошибка: номер стопки должен быть числом!");
                        Console.Write("Нажмите любую кнопку для выхода в меню: ");
                        Console.ReadKey();
                        break;
                    }
                    int num3 = int.Parse(temp_num3);
                    if (num3 > (inventory.Count) || num3 <= 0)
                    {
                        Console.WriteLine("Ошибка: взят несуществующий номер стопки!");
                        Console.Write("Нажмите любую кнопку для выхода в меню: ");
                        Console.ReadKey();
                        break;
                    }
                    
                    Console.Write("Введите число, на сколько частей нужно разделить стопку: ");
                    string temp_parts = Console.ReadLine();
                    try
                    {
                        int parts_test = int.Parse(temp_parts);
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine("Ошибка: количество частей должно быть числом!");
                        Console.Write("Нажмите любую кнопку для выхода в меню: ");
                        Console.ReadKey();
                        break;
                    }
                    int parts = int.Parse(temp_parts);
                    if (parts > inventory[num3 - 1].Count)
                    {
                        Console.WriteLine("Ошибка: количество частей не может быть больше количества предметов в стопке!");
                        
                        Console.Write("Нажмите любую кнопку для выхода в меню: ");
                        Console.ReadKey();
                        break;
                    }

                    try
                    {
                        ItemStack.SplitStack(inventory, inventory[num3 - 1], parts);
                        Console.Write("Успешно! Нажмите любую кнопку для выхода в меню: ");
                        Console.ReadKey();
                        break;
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine(e.Message);
                        Console.Write("Нажмите любую кнопку для выхода в меню: ");
                        Console.ReadKey();
                        break;
                    }
                    
                case "4":
                    Console.Clear();
                    Console.Write("Введите порядковый номер первой стопки: ");
                    string temp_num41 = Console.ReadLine();
                    Console.Write("Введите порядковый номер второй стопки: ");
                    string temp_num42 = Console.ReadLine();
                    try
                    {
                        int num1_test = int.Parse(temp_num41);
                        int num2_test = int.Parse(temp_num42);
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine("Ошибка: номера стопок должны быть числами!");
                        Console.Write("Нажмите любую кнопку для выхода в меню: ");
                        Console.ReadKey();
                        break;
                    }
                    int num41 = int.Parse(temp_num41);
                    int num42 = int.Parse(temp_num42);
                    if ((num41 > (inventory.Count) || num42 > (inventory.Count)) || (num41 <= 0 || num42 <= 0))
                    {
                        Console.WriteLine("Ошибка: взят несуществующий номер стопки!");
                        Console.Write("Нажмите любую кнопку для выхода в меню: ");
                        Console.ReadKey();
                        break;
                    }
                    
                    ItemStack.CompareStacks(inventory[num41 - 1], inventory[num42 - 1]);
                    Console.Write("Нажмите любую кнопку для выхода в меню: ");
                    Console.ReadKey();
                    break;
                
                case "5":
                    Console.Clear();
                    ItemStack.ShowStacks(inventory);
                    Console.Write("Нажмите любую кнопку для выхода в меню: ");
                    Console.ReadKey();
                    break;
                
                case "0":
                    return;
                      
            }
        }

    }
}
