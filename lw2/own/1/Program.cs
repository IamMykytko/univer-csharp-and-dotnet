using System; 

namespace Lab2_Task1 
{ 
    // Базовий клас 
    abstract class Document 
    { 
        public string Number { get; set; } 
        public DateTime Date { get; set; } 
        public string Sender { get; set; } 
        public Document() 
        { 
            Date = DateTime.Now; 
        } 
        public virtual void PrintInfo() 
        { 
            Console.WriteLine($"Документ №{Number} від {Date:dd.MM.yyyy}"); 
            Console.WriteLine($"Відправник: {Sender}"); 
        } 
    }

    // Рахунок (успадкування) 

    /// <summary>
    /// 
    /// </summary>
    class Rakhunok : Document 
    { 
        public decimal Sum { get; set; } 
        public string Client { get; set; } 
        public override void PrintInfo() 
        {
            base.PrintInfo(); 
            Console.WriteLine($"Клієнт: {Client}"); 
            Console.WriteLine($"Сума до сплати: {Sum} грн"); 
        } 
        public void CalculateVAT() // додатковий метод 
        { 
            Console.WriteLine($"ПДВ (20%): {Sum * 0.2m} грн"); 
        } 
    } 

    // Квитанція (успадкування) 
    class Kvytantsiya : Document 
    { 
        public decimal AmountPaid { get; set; } 
        public DateTime PaymentDate { get; set; } 
        public bool IsPaid { get; set; } 
        public override void PrintInfo() 
        { 
            base.PrintInfo(); 
            Console.WriteLine($"Оплачено: {AmountPaid} грн ({(IsPaid ? "так" : "ні")})"); 
            Console.WriteLine($"Дата оплати: {PaymentDate:dd.MM.yyyy}"); 
        } 
        public void ConfirmPayment() // додатковий метод 
        { 
            IsPaid = true; 
            PaymentDate = DateTime.Now; 
            Console.WriteLine("Квитанцію підтверджено!"); 
        } 
    } 
    // Накладна (успадкування) 
    class Nakladna : Document 
    { 
        public string Goods { get; set; } 
        public int Quantity { get; set; } 
        public decimal PricePerUnit { get; set; } 
        public override void PrintInfo() 
        { 
            base.PrintInfo(); 
            Console.WriteLine($"Товар: {Goods}"); 
            Console.WriteLine($"Кількість: {Quantity} шт."); 
            Console.WriteLine($"Ціна за одиницю: {PricePerUnit} грн"); 
            Console.WriteLine($"Загальна вартість: {Quantity * PricePerUnit} грн"); 
        } 
        public void Ship() // додатковий метод 
        { 
            Console.WriteLine($"Накладна відправлена. Товар: {Goods} ({Quantity} шт.)"); 
        } 
    } 

    class Program 
    { 
        static void Main(string[] args) 
        { 
            Console.WriteLine("=== Демонстрація ієрархії ==="); 

            // Поліморфізм 
            Document doc1 = new Rakhunok { Number = "R-001", Sender = "ТОВ Альфа", Client = "Іванов І.І.", Sum = 12500 }; 
            doc1.PrintInfo(); 
            ((Rakhunok)doc1).CalculateVAT(); 

            Console.WriteLine("\n---"); 

            Document doc2 = new Kvytantsiya { Number = "K-123", Sender = "Магазин", AmountPaid = 850 }; 
            ((Kvytantsiya)doc2).ConfirmPayment(); 
            doc2.PrintInfo(); 

            Console.WriteLine("\n---"); 

            Nakladna doc3 = new Nakladna { Number = "N-456", Sender = "Постачальник", Goods = "Ноутбуки", Quantity = 5, PricePerUnit = 18500 }; 
            doc3.PrintInfo();
            doc3.Ship(); 

            Console.ReadKey(); 

        } 

    } 

} 