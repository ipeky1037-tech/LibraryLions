using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

class Loan : IComparable<Loan>
{
    public string Title { get; set; }
    public string Member { get; set; }
    public string BookCode { get; set; }

    public DateTime LoanDate { get; set; }

    public DateTime DueDate
    {
        get { return LoanDate.AddDays(14); }
    }

    public DateTime ReturnDate { get; set; }

    public int LateDays
    {
        get
        {
            return Math.Max(0, (ReturnDate - DueDate).Days);
        }
    }

    public decimal LateFee
    {
        get { return LateDays * 5m; }
    }

    public Loan(string title, string member, string bookCode,
                DateTime loanDate, DateTime returnDate)
    {
        Title = title;
        Member = member;
        BookCode = bookCode;
        LoanDate = loanDate;
        ReturnDate = returnDate;
    }

    public int CompareTo(Loan other)
    {
        return DueDate.CompareTo(other.DueDate);
    }

    public string GetReceipt()
    {
        StringBuilder receipt = new StringBuilder();

        receipt.AppendLine("===== LIBRARY LOAN RECEIPT =====");
        receipt.AppendLine("Member: " + Member);
        receipt.AppendLine("Book Title: " + Title);
        receipt.AppendLine("Book Code: " + BookCode);
        receipt.AppendLine("Loan Date: " + LoanDate.ToString("dd.MM.yyyy"));
        receipt.AppendLine("Due Date: " + DueDate.ToString("dd.MM.yyyy"));
        receipt.AppendLine("Return Date: " + ReturnDate.ToString("dd.MM.yyyy"));
        receipt.AppendLine("Late Days: " + LateDays);
        receipt.AppendLine("Late Fee: " + LateFee + " TL");
        receipt.AppendLine("===============================");

        return receipt.ToString();
    }
}

class Program
{
    static void Main()
    {
        List<Loan> loans = new List<Loan>();

        Console.Write("How many loans? ");
        int count = int.Parse(Console.ReadLine());

        for (int i = 0; i < count; i++)
        {
            Console.WriteLine("\nLoan " + (i + 1));

            Console.Write("Member Name: ");
            string member = Console.ReadLine().Trim();

            Console.Write("Book Title: ");
            string title = Console.ReadLine().Trim();

            string bookCode;

            while (true)
            {
                Console.Write("Book Code (LIB-2026-0042): ");
                bookCode = Console.ReadLine().Trim();

                string[] parts = bookCode.Split('-');

                if (bookCode.StartsWith("LIB-") && parts.Length == 3)
                {
                    break;
                }

                Console.WriteLine("Invalid book code. Try again.");
            }

            DateTime loanDate;

            Console.Write("Loan Date (dd.MM.yyyy): ");

            while (!DateTime.TryParseExact(
                Console.ReadLine(),
                "dd.MM.yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out loanDate))
            {
                Console.Write("Invalid date. Try again (dd.MM.yyyy): ");
            }

            DateTime returnDate;

            Console.Write("Return Date (dd.MM.yyyy): ");

            while (!DateTime.TryParseExact(
                Console.ReadLine(),
                "dd.MM.yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out returnDate))
            {
                Console.Write("Invalid date. Try again (dd.MM.yyyy): ");
            }

            Loan loan = new Loan(
                title, member, bookCode, loanDate, returnDate
            );

            loans.Add(loan);

            Console.WriteLine("\n" + loan.GetReceipt());
        }

        // Bonus: Sort loans by DueDate
        loans.Sort();

        Console.WriteLine("\n===== LOANS SORTED BY DUE DATE =====");

        foreach (Loan loan in loans)
        {
            Console.WriteLine(
                loan.Member + " - " +
                loan.Title + " - " +
                loan.DueDate.ToString("dd.MM.yyyy")
            );
        }
    }
}