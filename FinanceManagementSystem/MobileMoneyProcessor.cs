     public class MobileMoneyProcessor : ITransactionProcessor
     {
         public void Process(Transaction transaction)
         {
             Console.WriteLine($"Mobile Money: Amount: {transaction.Amount}, Category: {transaction.Category}");
         }
     }
     