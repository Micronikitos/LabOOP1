using System;
using System.Collections.Generic;

namespace LabOOP1
{
    class Program
    {
        static void Main()
        {
            VendingMachine machine = new VendingMachine();
            machine.Run();
        }
    }

    public class Product
    {
        public string Name;
        public decimal Price;
        public int Quantity;
        public string Code;

        public Product(string code, string name, decimal price, int quantity)
        {
            Code = code;
            Name = name;
            Price = price;
            Quantity = quantity;
        }
    }

    public class VendingMachine
    {
        private List<Product> _products;
        private Dictionary<decimal, int> _coins;
        private decimal _currentBalance;
        private bool _isAdminMode;

        public VendingMachine()
        {
            _products = new List<Product>();
            _coins = new Dictionary<decimal, int>();
            _currentBalance = 0;
            _isAdminMode = false;
            
            _products.Add(new Product("A1", "Сок",50, 10));
            _products.Add(new Product("A2", "Чипсы",35, 15));
            _products.Add(new Product("A3", "Жвачка",60, 8));
            _products.Add(new Product("B1", "Вода",40, 20));
            _products.Add(new Product("B2", "Леденец",99, 12));
            
            _coins.Add(1, 100);
            _coins.Add(2, 100);
            _coins.Add(5, 50);
            _coins.Add(10, 50);
            _coins.Add(50, 20);
            _coins.Add(100, 10);
        }

        public void Run()
        {
            bool running = true;
            
            while (running)
            {
                Console.Clear();
                Console.WriteLine("=== ВЕНДИНГОВЫЙ АВТОМАТ ===");
                Console.WriteLine("1. Показать товары");
                Console.WriteLine("2. Вставить монеты");
                Console.WriteLine("3. Выбрать товар");
                Console.WriteLine("4. Вернуть деньги");
                Console.WriteLine("5. Администраторский режим");
                Console.WriteLine("0. Выход");
                Console.WriteLine("Текущий баланс: " + _currentBalance + " руб.");
                Console.Write("Выберите опцию: ");

                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    ShowProducts();
                }
                else if (choice == "2")
                {
                    InsertCoins();
                }
                else if (choice == "3")
                {
                    SelectProduct();
                }
                else if (choice == "4")
                {
                    ReturnCoins();
                }
                else if (choice == "5")
                {
                    ToggleAdminMode();
                }
                else if (choice == "0")
                {
                    running = false;
                }
                else
                {
                    Console.WriteLine("Неверный выбор!");
                    Console.ReadKey();
                }
            }
        }

        private void ShowProducts()
        {
            Console.Clear();
            Console.WriteLine("=== ДОСТУПНЫЕ ТОВАРЫ ===");
            Console.WriteLine("Код\tНазвание\tЦена\tКоличество");
            Console.WriteLine("----------------------------------");

            for (int i = 0; i < _products.Count; i++)
            {
                Product product = _products[i];
                Console.WriteLine(product.Code + "\t" + product.Name + "\t\t" + product.Price + " руб.\t" + product.Quantity);
            }

            Console.WriteLine("\nНажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }

        private void InsertCoins()
        {
            Console.Clear();
            Console.WriteLine("=== ВСТАВКА МОНЕТ ===");
            Console.WriteLine("Доступные номиналы: 1, 2, 5, 10, 50, 100 руб.");
            Console.Write("Введите номинал монеты (0 для отмены): ");

            string input = Console.ReadLine();
            decimal denomination;
            bool success = decimal.TryParse(input, out denomination);
            
            if (success && _coins.ContainsKey(denomination))
            {
                if (denomination == 0) return;

                Console.Write("Введите количество монет: ");
                string quantityInput = Console.ReadLine();
                int quantity;
                bool quantitySuccess = int.TryParse(quantityInput, out quantity);
                
                if (quantitySuccess && quantity > 0)
                {
                    _coins[denomination] = _coins[denomination] + quantity;
                    _currentBalance = _currentBalance + (denomination * quantity);
                    Console.WriteLine("Добавлено " + quantity + " монет по " + denomination + " руб.");
                    Console.WriteLine("Новый баланс: " + _currentBalance + " руб.");
                }
                else
                {
                    Console.WriteLine("Неверное количество!");
                }
            }
            else
            {
                Console.WriteLine("Неверный номинал монеты!");
            }

            Console.WriteLine("Нажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }

        private void SelectProduct()
        {
            Console.Clear();
            Console.WriteLine("=== ВЫБОР ТОВАРА ===");
            ShowProducts();
            Console.Write("\nВведите код товара: ");
            string code = Console.ReadLine().ToUpper();

            Product foundProduct = null;
            for (int i = 0; i < _products.Count; i++)
            {
                if (_products[i].Code == code)
                {
                    foundProduct = _products[i];
                    break;
                }
            }

            if (foundProduct == null)
            {
                Console.WriteLine("Товар не найден!");
            }
            else if (foundProduct.Quantity == 0)
            {
                Console.WriteLine("Товар закончился!");
            }
            else if (_currentBalance < foundProduct.Price)
            {
                Console.WriteLine("Недостаточно средств! Нужно " + foundProduct.Price + " руб., у вас " + _currentBalance + " руб.");
            }
            else
            {
                foundProduct.Quantity = foundProduct.Quantity - 1;
                decimal change = _currentBalance - foundProduct.Price;
                _currentBalance = 0;

                Console.WriteLine("Вы получили: " + foundProduct.Name);
                Console.WriteLine("Сдача: " + change + " руб.");

                if (change > 0)
                {
                    GiveChange(change);
                }
            }

            Console.WriteLine("Нажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }

        private void GiveChange(decimal amount)
        {
            Console.WriteLine("Выдаваемая сдача:");
            
            List<decimal> coinTypes = new List<decimal>();
            foreach (var coin in _coins)
            {
                coinTypes.Add(coin.Key);
            }
            coinTypes.Sort();
            coinTypes.Reverse();

            decimal remainingChange = amount;
            
            for (int i = 0; i < coinTypes.Count; i++)
            {
                decimal coin = coinTypes[i];
                
                if (remainingChange >= coin && _coins[coin] > 0)
                {
                    int maxCoins = (int)(remainingChange / coin);
                    int availableCoins = _coins[coin];
                    
                    int coinsToUse = maxCoins;
                    if (availableCoins < maxCoins)
                    {
                        coinsToUse = availableCoins;
                    }
                    
                    _coins[coin] = _coins[coin] - coinsToUse;
                    remainingChange = remainingChange - (coin * coinsToUse);
                    Console.WriteLine(coinsToUse + " монет по " + coin + " руб.");
                }
            }

            if (remainingChange > 0)
            {
                Console.WriteLine("Не удалось выдать полную сдачу! Остаток: " + remainingChange + " руб.");
            }
        }

        private void ReturnCoins()
        {
            Console.Clear();
            Console.WriteLine("Возвращено: " + _currentBalance + " руб.");
            GiveChange(_currentBalance);
            _currentBalance = 0;
            Console.WriteLine("Нажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }

        private void ToggleAdminMode()
        {
            Console.Clear();
            Console.Write("Введите пароль администратора: ");
            string password = Console.ReadLine();

            if (password == "12345678")
            {
                _isAdminMode = !_isAdminMode;
                if (_isAdminMode)
                {
                    Console.WriteLine("Администраторский режим включен");
                    AdminMenu();
                }
                else
                {
                    Console.WriteLine("Администраторский режим выключен");
                }
            }
            else
            {
                Console.WriteLine("Неверный пароль!");
            }

            Console.WriteLine("Нажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }

        private void AdminMenu()
        {
            bool inAdminMenu = true;
            
            while (inAdminMenu && _isAdminMode)
            {
                Console.Clear();
                Console.WriteLine("=== АДМИНИСТРАТОРСКИЙ РЕЖИМ ===");
                Console.WriteLine("1. Пополнить товары");
                Console.WriteLine("2. Пополнить монеты");
                Console.WriteLine("3. Собрать деньги");
                Console.WriteLine("4. Показать статистику");
                Console.WriteLine("5. Выйти из админ режима");
                Console.Write("Выберите опцию: ");

                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    RestockProducts();
                }
                else if (choice == "2")
                {
                    RestockCoins();
                }
                else if (choice == "3")
                {
                    CollectMoney();
                }
                else if (choice == "4")
                {
                    ShowStatistics();
                }
                else if (choice == "5")
                {
                    _isAdminMode = false;
                    inAdminMenu = false;
                }
                else
                {
                    Console.WriteLine("Неверный выбор!");
                    Console.ReadKey();
                }
            }
        }

        private void RestockProducts()
        {
            Console.Clear();
            Console.WriteLine("=== ПОПОЛНЕНИЕ ТОВАРОВ ===");
            ShowProducts();

            Console.Write("Введите код товара: ");
            string code = Console.ReadLine().ToUpper();

            Product foundProduct = null;
            for (int i = 0; i < _products.Count; i++)
            {
                if (_products[i].Code == code)
                {
                    foundProduct = _products[i];
                    break;
                }
            }

            if (foundProduct == null)
            {
                Console.WriteLine("Товар не найден!");
            }
            else
            {
                Console.Write("Введите количество для добавления к " + foundProduct.Name + ": ");
                string input = Console.ReadLine();
                int quantity;
                bool success = int.TryParse(input, out quantity);
                
                if (success && quantity > 0)
                {
                    foundProduct.Quantity = foundProduct.Quantity + quantity;
                    Console.WriteLine("Товар " + foundProduct.Name + " пополнен. Новое количество: " + foundProduct.Quantity);
                }
                else
                {
                    Console.WriteLine("Неверное количество!");
                }
            }

            Console.WriteLine("Нажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }

        private void RestockCoins()
        {
            Console.Clear();
            Console.WriteLine("=== ПОПОЛНЕНИЕ МОНЕТ ===");
            Console.WriteLine("Доступные номиналы: 1, 2, 5, 10, 50, 100 руб.");

            Console.Write("Введите номинал: ");
            string input = Console.ReadLine();
            decimal denomination;
            bool success = decimal.TryParse(input, out denomination);
            
            if (success && _coins.ContainsKey(denomination))
            {
                Console.Write("Введите количество: ");
                string quantityInput = Console.ReadLine();
                int quantity;
                bool quantitySuccess = int.TryParse(quantityInput, out quantity);
                
                if (quantitySuccess && quantity > 0)
                {
                    _coins[denomination] = _coins[denomination] + quantity;
                    Console.WriteLine("Монеты пополнены. Новое количество " + denomination + " руб.: " + _coins[denomination]);
                }
                else
                {
                    Console.WriteLine("Неверное количество!");
                }
            }
            else
            {
                Console.WriteLine("Неверный номинал!");
            }

            Console.WriteLine("Нажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }

        private void CollectMoney()
        {
            Console.Clear();
            decimal total = 0;
            
            foreach (var coin in _coins)
            {
                total = total + (coin.Key * coin.Value);
            }
            
            Console.WriteLine("Собрано денег: " + total + " руб.");
            
            List<decimal> coinTypes = new List<decimal>();
            foreach (var coin in _coins)
            {
                coinTypes.Add(coin.Key);
            }
            
            for (int i = 0; i < coinTypes.Count; i++)
            {
                _coins[coinTypes[i]] = 0;
            }

            Console.WriteLine("Деньги собраны, монеты обнулены.");
            Console.WriteLine("Нажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }

        private void ShowStatistics()
        {
            Console.Clear();
            Console.WriteLine("=== СТАТИСТИКА ===");

            Console.WriteLine("\nТовары:");
            for (int i = 0; i < _products.Count; i++)
            {
                Console.WriteLine(_products[i].Name + ": " + _products[i].Quantity + " шт.");
            }

            Console.WriteLine("\nМонеты:");
            foreach (var coin in _coins)
            {
                Console.WriteLine(coin.Key + " руб.: " + coin.Value + " шт.");
            }

            decimal totalMoney = 0;
            foreach (var coin in _coins)
            {
                totalMoney = totalMoney + (coin.Key * coin.Value);
            }
            Console.WriteLine("\nОбщая сумма: " + totalMoney + " руб.");

            Console.WriteLine("Нажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }
    }
}
