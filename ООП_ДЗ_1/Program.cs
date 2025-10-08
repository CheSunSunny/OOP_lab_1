using System;
using System.Collections.Generic;
using System.Linq;

namespace OOP_lab_1
{
    public class VendingMachine
    {
        // поля
        public int Credit { get; private set; } = 0;
        public int Revenue { get; private set; } = 0;

        public List<Product> AllProducts { get; } = new List<Product>();
        public List<Product> AvailableProducts => AllProducts.Where(p => p.Count > 0).ToList();

        public VendingMachine()
        {
            AllProducts = new List<Product> {
                new Product("Шоколад \"Аленка\"", 50, 7),
                new Product("Пряник \"Тульский\"", 45, 4),
                new Product("Вода \"Святой источник\"", 37, 10),
                new Product("Чипсы \"Русская картошка\"", 70, 3)
            };
        }
        public void DisplayProducts(List<Product> products)
        {
            for (int i = 0; i < products.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {products[i].Info}");
            }
        }
        public void InsertCoin(Coin coin) => Credit += coin.Denomination;
        public void Purchase(int productNumber)
        {
            if (productNumber <= 0 || productNumber > AvailableProducts.Count)
                throw new ArgumentException($"Продукта с номером {productNumber} не существует. Доступные: 1-{AvailableProducts.Count}");
            Product product = AvailableProducts[productNumber - 1];
            if (Credit < product.Price)
                throw new ArgumentException($"Не хватает {product.Price - Credit} руб. для покупки");
            Credit -= product.Price;
            product.Purchase();
            Revenue += product.Price;
            Console.WriteLine("Успешно!");
        }
        public void ReturnChange()
        {
            Console.WriteLine($"Ваша сдача: {Credit} руб.");
            Credit = 0;
        }

        public void AddNewProduct(string productName, int productPrice, int productCount)
        {
            AllProducts.Add(new Product(productName, productPrice, productCount));
        }
        public void RestockProduct(int productNumber, int additionalCount)
        {
            if (productNumber <= 0 || productNumber > AllProducts.Count)
                throw new ArgumentException($"Продукта с номером {productNumber} не существует. Доступные: 1-{AllProducts.Count}");
            Product product = AllProducts[productNumber - 1];
            product.Add(additionalCount);
        }
        public void TakeRevenue()
        {
            if (Revenue == 0)
                Console.WriteLine("Нет средств для сбора");
            else
            {
                Console.WriteLine($"Успешно! Собранные средства: {Revenue} руб.");
                Revenue = 0;
            }
        }
    }
    public class Coin
    {
        public int Denomination { get; private set; }

        public Coin(int denomination)
        {
            if (!new[] { 1, 2, 5, 10, 50, 100, 200, 500, 1000 }.Contains(denomination))
                throw new ArgumentException("Номинал монеты не валиден, доступные номиналы: 1, 2, 5, 10, 50, 100, 200, 500, 1000");
            Denomination = denomination;
        }
    }


    public class Product
    {
        // автосвойства
        public string Name { get; }
        public int Price { get; }

        // поле и свойство с проверкой при установке значения
        private int count;
        public int Count
        {
            get => count;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Количество не может быть отрицательным");
                count = value;
            }
        }

        // конструктор
        public Product(string productName, int productPrice, int productCount)
        {
            if (string.IsNullOrWhiteSpace(productName))
                throw new ArgumentException("Название товара не может быть пустым");
            if (productName.Length >= 50)
                throw new ArgumentException("Название товара слишком длинное");
            Name = productName;

            if (productPrice <= 0)
                throw new ArgumentException("Стоимость должна быть положительной");
            if (productPrice > 1000000000)
                throw new ArgumentException("Стоимость слишком высокая");
            Price = productPrice;

            Count = productCount;
        }

        public string Info { get => $"{Name}, цена: {Price} руб., кол-во: {Count} шт."; }

        public void Purchase()
        {
            --Count;
        }
        public void Add(int additionalCount)
        {
            if (additionalCount <= 0)
                throw new ArgumentException("Количество должно быть положительным");
            Count += additionalCount;
        }
    }

    public class MainMenu
    {
        public VendingMachine vending { get; set; }
        public MainMenu(VendingMachine vendingMachine)
        {
            vending = vendingMachine;
        }

        public void RunMainMenu()
        {
            while (true)
            {
                Console.WriteLine(
                    "\nМеню:\n" +
                    "1. Выбрать и купить товар\n" +
                    "2. Внести монеты\n" +
                    "3. Получить сдачу\n" +
                    "4. Режим администратора\n" +
                    "0. Выход"
                    );
                Console.Write("Введите номер команды: ");
                switch (Console.ReadLine())
                {
                    case "1":
                        ChooseAndPurchase();
                        break;
                    case "2":
                        InsertCoins();
                        break;
                    case "3":
                        vending.ReturnChange();
                        break;
                    case "4":
                        new AdminMenu(vending).RunAdminMenu();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Такой команды нет, введите число от 0 до 5");
                        break;
                }
            }

        }
        private void ChooseAndPurchase()
        {
            if (!vending.AvailableProducts.Any())
            {
                Console.WriteLine("Товары закончились! Приходите позже");
                return;
            }
            Console.WriteLine("\nДоступные товары:");
            vending.DisplayProducts(vending.AvailableProducts);
            Console.WriteLine("0. Назад");
            Console.WriteLine($"Баланс: {vending.Credit} руб.");
            int productNumber;
            while (true)
            {
                Console.Write("Введите номер товара, который хотите приобрести: ");
                if (!int.TryParse(Console.ReadLine(), out int num))
                {
                    Console.WriteLine("Ошибка, введите целое число");
                }
                else
                {
                    productNumber = num;
                    if (productNumber == 0)
                        return;
                    try
                    {
                        vending.Purchase(productNumber);
                        break;
                    }
                    catch (ArgumentException e)
                    {
                        Console.WriteLine(e.Message);
                    }
                }
            }
        }
        private void InsertCoins()
        {
            while (true)
            {
                int coin;
                while (true)
                {
                    Console.Write("\nВведите номинал монеты (или 0, чтобы вернуться в меню): ");
                    if (!int.TryParse(Console.ReadLine(), out int result))
                        Console.WriteLine("Ошибка, введите целое число");
                    else
                    {
                        coin = result;
                        break;
                    }
                }
                if (coin == 0)
                    return;
                try
                {
                    vending.InsertCoin(new Coin(coin));
                    Console.WriteLine($"Успешно! Баланс: {vending.Credit} руб.");
                }
                catch (ArgumentException e)
                {
                    Console.WriteLine(e.Message);
                }
            }
        }
    }
    public class AdminMenu
    {
        public VendingMachine vending { get; set; }
        public AdminMenu(VendingMachine vendingMachine)
        {
            vending = vendingMachine;
        }

        public void RunAdminMenu()
        {
            while (true)
            {
                Console.WriteLine(
                    "\nМеню администратора:\n" +
                    "1. Пополнить ассортимент\n" +
                    "2. Забрать выручку\n" +
                    "0. Выйти из режима администратора");
                Console.Write("Введите номер команды: ");
                switch (Console.ReadLine())
                {
                    case "1":
                        AddProducts();
                        break;
                    case "2":
                        vending.TakeRevenue();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Такой команды нет, введите число от 0 до 2");
                        break;
                }
            }
        }
        public void AddProducts()
        {
            while (true)
            {
                Console.WriteLine("\nДоступный ассортимент:");
                vending.DisplayProducts(vending.AllProducts);
                Console.WriteLine("\nЧто хотите сделать?");
                Console.WriteLine("1. Пополнить существующий товар\n" +
                    "2. Добавить новый товар\n" +
                    "0. Назад");
                Console.Write("Введите номер команды: ");
                switch (Console.ReadLine())
                {
                    case "1":
                        string[] existingProduct;
                        while (true)
                        {
                            Console.Write("Введите номер и количество товара через пробел: ");
                            existingProduct = Console.ReadLine().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                            if (existingProduct.Length == 2 &&
                                int.TryParse(existingProduct[0], out int number) &&
                                int.TryParse(existingProduct[1], out int addcount))
                            {
                                try
                                {
                                    vending.RestockProduct(number, addcount);
                                    Console.WriteLine("Товар добавлен!");
                                    break;
                                }
                                catch (ArgumentException e)
                                {
                                    Console.WriteLine(e.Message);
                                }
                            }
                            else
                            {
                                Console.WriteLine("Ошибка! Формат: Номер Количество");
                            }
                        }
                        break;
                    case "2":
                        string[] newProduct;
                        while (true)
                        {
                            Console.WriteLine("Введите название, цену в руб. и количество товара через запятую:");
                            newProduct = Console.ReadLine().Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                            if (newProduct.Length == 3 && 
                                int.TryParse(newProduct[1], out int price) &&
                                int.TryParse(newProduct[2], out int count))
                            {
                                string name = newProduct[0].Trim();
                                vending.AddNewProduct(name, price, count);
                                Console.WriteLine("Товар добавлен!");
                                break;
                            }
                            else
                            {
                                Console.WriteLine("Ошибка! Формат: Название Цена Количество");
                            }
                        }
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Такой команды нет, введите число от 0 до 2");
                        break;
                }
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            new MainMenu(new VendingMachine()).RunMainMenu();
        }
    }
}
