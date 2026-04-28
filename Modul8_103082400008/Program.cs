using System;

namespace modul8_NIM
{
    class Program
    {
        static void Main(string[] args)
        {
            BankTransferConfig bankConfig = new BankTransferConfig();

            if (bankConfig.config.lang == "en")
            {
                Console.WriteLine("Please insert the amount of money to transfer:");
            }
            else if (bankConfig.config.lang == "id")
            {
                Console.WriteLine("Masukkan jumlah uang yang akan ditransfer:");
            }

            int amount = Convert.ToInt32(Console.ReadLine());

            int fee = 0;
            if (amount <= bankConfig.config.transfer.threshold)
            {
                fee = bankConfig.config.transfer.low_fee;
            }
            else
            {
                fee = bankConfig.config.transfer.high_fee;
            }

            int totalAmount = amount + fee;

            if (bankConfig.config.lang == "en")
            {
                Console.WriteLine("Transfer fee = " + fee);
                Console.WriteLine("Total amount = " + totalAmount);
                Console.WriteLine("Select transfer method:");
            }
            else if (bankConfig.config.lang == "id")
            {
                Console.WriteLine("Biaya transfer = " + fee);
                Console.WriteLine("Total biaya = " + totalAmount);
                Console.WriteLine("Pilih metode transfer:");
            }

            for (int i = 0; i < bankConfig.config.methods.Count; i++)
            {
                Console.WriteLine((i + 1) + ". " + bankConfig.config.methods[i]);
            }
            
            Console.ReadLine(); 

            if (bankConfig.config.lang == "en")
            {
                Console.WriteLine("Please type \"" + bankConfig.config.confirmation.en + "\" to confirm the transaction:");
                string confirm = Console.ReadLine();
                if (confirm == bankConfig.config.confirmation.en)
                {
                    Console.WriteLine("The transfer is completed");
                }
                else
                {
                    Console.WriteLine("Transfer is cancelled");
                }
            }
            else if (bankConfig.config.lang == "id")
            {
                Console.WriteLine("Ketik \"" + bankConfig.config.confirmation.id + "\" untuk mengkonfirmasi transaksi:");
                string confirm = Console.ReadLine();
                if (confirm == bankConfig.config.confirmation.id)
                {
                    Console.WriteLine("Proses transfer berhasil");
                }
                else
                {
                    Console.WriteLine("Transfer dibatalkan");
                }
            }
        }
    }
}