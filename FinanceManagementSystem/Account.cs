   public class Account
   {
       public string AccountNumber { get; }
       protected decimal Balance { get; private set; }

       public Account(string accountNumber, decimal initialBalance)
       {
           AccountNumber = accountNumber;
           Balance = initialBalance;
       }

       public virtual void ApplyTransaction(Transaction transaction)
       {
           Balance -= transaction.Amount;
       }
   }
   