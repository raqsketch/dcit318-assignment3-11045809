     public class CryptoWalletProcessor : ITransactionProcessor
     {
         public void Process(Transaction transaction)
         {
             Console.WriteLine($"Crypto Wallet: Amount: {transaction.Amount}, Category: {transaction.Category}");
         }
     }
     