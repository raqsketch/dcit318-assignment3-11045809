   using System;
   using System.Collections.Generic;

   public class Repository<T>
   {
       private List<T> items = new List<T>();

       public void Add(T item)
       {
           items.Add(item);
       }

       public List<T> GetAll()
       {
           return items;
       }

       public T? GetById(Func<T, bool> predicate)
       {
           return items.Find(new Predicate<T>(predicate));
       }

       public bool Remove(Func<T, bool> predicate)
       {
           var itemToRemove = items.Find(new Predicate<T>(predicate));
           if (itemToRemove != null)
           {
               items.Remove(itemToRemove);
               return true;
           }
           return false;
       }
   }
   