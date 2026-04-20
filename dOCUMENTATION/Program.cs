using System;
namespace Documentation
{
    class Program
    {
        static void Main(string[] args)
        {
            do
            {
                Console.WriteLine("Enter the name:");
                var name = Console.ReadLine();
                Console.WriteLine("Enter the last name:");
                var lname = Console.ReadLine();
                Console.WriteLine("Enter the hire date (yyyy-MM-dd) or leave empty for current date:");
                var hireDateInput = Console.ReadLine();
                DateTime? hireDate = null;


                if (DateTime.TryParse(hireDateInput, out DateTime parsedHireDate))
                {
                    hireDate = parsedHireDate;
                }
                else
                {
                    Console.WriteLine("Invalid date format. Please enter the date in yyyy-MM-dd format.");
                    continue;
                }

              
                    var empId = generat.Generate(name, lname, hireDate);
                    var code = Pass(8);
                Console.WriteLine($"Generated Code: {empId}");
                    Console.WriteLine($"Generated Password: {code}");
                
                Console.WriteLine($"{{\n  \"name\": \"{name}\",\n  \"lastName\": \"{lname}\",\n  \"hireDate\": \"{hireDate?.ToString("yyyy-MM-dd")}\",\n  \"employeeId\": \"{empId}\",\n  \"password\": \"{code}\"\n}}");
                
            }while (true);
            Console.ReadKey();
        }

        /// <include file='docs.xml' path='docs/members[@name="generat.Generate"]/*' />
        public class generat
        {
            public static int LastSequence { get; set; } = 1;
            public static string Generate(string name, string lname, DateTime? hireDate)
            {
                if (name is null)
                    throw new InvalidOperationException($"{nameof(name)} cannot be null.");

                if (lname is null) throw new InvalidOperationException($"{nameof(lname)} cannot be null.");

                if (hireDate is null)
                {
                    hireDate = DateTime.Now;
                }
                else
                {
                    if (hireDate.Value.Date < DateTime.Now.Date)
                        throw new InvalidOperationException($"{nameof(hireDate)} cannot be null.");
                }

                var yearHire = hireDate.Value.ToString("yy");
                var monthHire = hireDate.Value.ToString("MM");
                var dayHire = hireDate.Value.ToString("dd");

                var cod = $"{name.ToUpper()[0]}{lname.ToUpper()[0]}{yearHire}{monthHire}{dayHire}{LastSequence:000}";

                LastSequence++;

                return cod;
            }
        }

        public static string Pass(int length)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            var result = "";
            Random random = new Random();

            while (length > 0)
            {
                result = string.Concat(result, chars[random.Next(chars.Length)]);
                length--;
            }
            return result;

        }

    }
}
