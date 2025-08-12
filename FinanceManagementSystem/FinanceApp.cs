   using System;
   using System.Collections.Generic;

   public class FinanceApp
   {
       private List<Transaction> _transactions = new List<Transaction>();

       public void Run()
       {
           // Instantiate a SavingsAccount
           var savingsAccount = new SavingsAccount("SA123456", 1000);

           // Create three Transaction records
           var transaction1 = new Transaction(1, DateTime.Now, 150, "Groceries");
           var transaction2 = new Transaction(2, DateTime.Now, 200, "Utilities");
           var transaction3 = new Transaction(3, DateTime.Now, 1200, "Entertainment");

           // Process each transaction
           ITransactionProcessor mobileMoneyProcessor = new MobileMoneyProcessor();
           ITransactionProcessor bankTransferProcessor = new BankTransferProcessor();
           ITransactionProcessor cryptoWalletProcessor = new CryptoWalletProcessor();

           // Process and apply transactions
           mobileMoneyProcessor.Process(transaction1);
           savingsAccount.ApplyTransaction(transaction1);
           _transactions.Add(transaction1);

           bankTransferProcessor.Process(transaction2);
           savingsAccount.ApplyTransaction(transaction2);
           _transactions.Add(transaction2);

           cryptoWalletProcessor.Process(transaction3);
           savingsAccount.ApplyTransaction(transaction3);
           _transactions.Add(transaction3);
       }
   }
   