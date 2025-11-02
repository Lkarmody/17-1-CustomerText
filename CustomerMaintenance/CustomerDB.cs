using System;
using System.Collections.Generic;
using System.IO;

namespace CustomerMaintenance
{
    public static class CustomerDB
    {
        // TODO: Add the directory and path here
        private const string Dir = @"C:\C#\Files\"; 
        private const string Path = Dir + "Customers.txt"; 
        private const string Sep = "|";

        public static void SaveCustomers(List<Customer> customers)
        {
            // TODO: Add code that writes the collection of Customer objects 
            // to a text file
            using StreamWriter textOut = new(
                new FileStream(Path, FileMode.Create, FileAccess.Write));

            foreach (Customer customer in customers)
            {
                textOut.Write(customer.FirstName + Sep);
                textOut.Write(customer.LastName + Sep);
                textOut.WriteLine(customer.Email);
            }
        }

        public static List<Customer> GetCustomers()
        {
            // TODO: Add code that reads a collection of Customer objects 
            // from a text file

            if (!Directory.Exists(Dir))
            {
                Directory.CreateDirectory(Dir);
            }

            using StreamReader textIn = new(
                new FileStream(Path, FileMode.OpenOrCreate, FileAccess.Read));

            List<Customer> customers = new();

            while (textIn.Peek () != -1)
            {
                string row = textIn.ReadLine() ?? "";
                string [] columns = row.Split(Sep);

                if (columns.Length == 3)
                {
                    string firstName = columns[0];
                    string lastName = columns[1];
                    string email = columns[2];


                    Customer customer = new(firstName, lastName, email);
                    customers.Add(customer);
                }
            }

            return customers;
        }
    }
}
