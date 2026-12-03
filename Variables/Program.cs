namespace Variables
{
     class Program
    {
        static void Main(string[] args)
        {
            /*int x;
            int y;

            x = 7;
            y = x + 3;

            Console.WriteLine(y);
            Console.ReadLine();
            */



            /* Console.WriteLine("what is your name");
             Console.Write("enter your firstname:");

             string myfirstname;
             myfirstname=Console.ReadLine();


             string mylastname;
             Console.Write("enter your lastname:");
             mylastname = Console.ReadLine();

             Console.WriteLine("Hello, " + myfirstname + " " +mylastname);

             Console.ReadLine();
            */




            /*

            Console.WriteLine("bob's big giveaway");
            Console.Write("choose a door 1,2 or 3:");
            string userValue= Console.ReadLine();
            string message = "";

            if(userValue=="1")
            {
                 message = "you won a car";
               
            }
            else if (userValue == "2")
            {
                 message = "you won a boat";
                
            }
            else if (userValue == "3")
            {
                 message = "you won a cat";
               
            }
            else 
            {
                 message = "Sorry, we didn't understand.";
                //message = message + "you lose.";
                message += "you lose.";
            }
            Console.WriteLine(message);

            Console.ReadLine();
            */




            /*Console.WriteLine("bob's big giveaway");
            Console.Write("choose a door 1,2 or 3:");
            string userValue = Console.ReadLine();

            string message = (userValue == "1") ? "boat" : "strand of lint";

            //Console.Write("you won a ");
            //Console.Write (message);
            //Console.Write(".");

            Console.WriteLine("you entered :{0}, therefore you won a {1}. ",  userValue, message);

            Console.ReadLine();

            */


            /*for (int i = 0; i < 10; i++)
            {
                if (i == 7)
                {
                    Console.WriteLine("found 7");
                    break;
                }
                
            }

                for (int myvalue = 0; myvalue < 10; myvalue++)
                {
                    Console.WriteLine(myvalue);
                }
                Console.ReadLine();
            */


            /*int[] numbers = new int[5];

             numbers[0] = 8;
             numbers[1] = 10;
             numbers[2] = 12;
             numbers[3] = 23;
             numbers[4] = 24;

             Console.WriteLine(numbers);
             Console.WriteLine(numbers.Length);
             Console.ReadLine();
            */


            /*
            string[] names = new string[]{ "sam", "anna", "candy", "sandy" };

            for (int i = 0; i < names.Length; i++)
            {
                Console.WriteLine(names[i]);
            }
            Console.ReadLine();
            foreach (string name in names)
            {
                Console.WriteLine(name);
            }
            Console.ReadLine();

            */

            /*
            string zig = "you can help others to get what you want";
            char[] charArray= zig.ToCharArray();
            Array.Reverse(charArray);
            foreach (char zigchar in charArray)
            {
                Console.Write(zigchar);
               
            }
            Console.ReadLine();
            */

        }
    }
}
