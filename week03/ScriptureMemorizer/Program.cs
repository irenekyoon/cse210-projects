// To exceed expectations, I added a File class so I could upload scripture text from a text file.

using System;

class Program
{
    static void Main(string[] args)
    {
        Reference reference2 = new Reference("1 Thessalonians", 5, 18, 19);
        // Scripture scripture2 = new Scripture(reference2, "In every thing give thanks: Quench not the Spirit.");
        File file = new File("scripture.txt");
        Scripture scripture2 = new Scripture(reference2, file);
        string ref2 = reference2.GetDisplayVerses();
        Console.Write($"{ref2} ");
        string scrip2 = scripture2.GetDisplayText();
        Console.WriteLine(scrip2);
        //Console.WriteLine(scripture2.GetDisplayText()); 
        //instead of using scrip2, can directly use Console.WriteLine(scripture2.GetDisplayText()); before and inside loop

        Console.WriteLine("Press Enter to continue or type 'quit' to finish.");

        do
        {
            string response = Console.ReadLine();

            if (response != "quit")
            {
                Console.Clear();
                Console.Write($"{ref2} ");
                scripture2.HideRandomWords(5);
                //Console.WriteLine(scripture2.GetDisplayText()); 
                //instead of using scrip2, can directly use Console.WriteLine(scripture2.GetDisplayText()); before and inside loop

                scrip2 = scripture2.GetDisplayText();  // update the variable so it holds the most recent version of the scripture string
                // otherwise, it will keep using the value stored originally (before the loop), which is the full verse with nothing hidden
                Console.WriteLine(scrip2);
                if (!scripture2.IsCompletelyHidden()) // when false, the "Press Enter..." message doesn't display.
                // the loop ends when the while condition becomes false (everything is hidden).(a separate issue from this if statement)
                {
                    Console.WriteLine("Press Enter to continue or type 'quit' to finish.");
                }
                // else
                // {
                //     Console.WriteLine("Thank you. The End"); //instead of here, put this outside of the loop
                // }

            }
            else
            {
                // Console.WriteLine("Thank you. The End"); //instead of here, put this outside of the loop
                break;              // breaks to leave loop and goes to the "Thank you..." message after the loop
            }
        } while (!scripture2.IsCompletelyHidden());  // second version: shorter. Consistent with IsCompletelyHidden();
        //} while (scripture2.IsCompletelyHidden() == false);  first version
        Console.WriteLine("Thank you. The End"); // put this line here instead of inside the loop in 2 separate places as body of else statement
    }
}
