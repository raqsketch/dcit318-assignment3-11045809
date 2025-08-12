     public class BankTransferProcessor : ITransactionProcessor
     {
         public void Process(Transaction transaction)
         {
             Console.WriteLine($"Bank Transfer: Amount: {transaction.Amount}, Category: {transaction.Category}");
         }
     }
     