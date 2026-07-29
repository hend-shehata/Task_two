namespace Task_two
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("welcome to App menue selection");
            List<int> numbers = new List<int>();

            bool bIscheck = true;
            while (bIscheck)
            {
                Console.WriteLine("please select an option: ");
                Console.WriteLine("P - Print numbers");
                Console.WriteLine("A - Add numbers");
                Console.WriteLine("M - Display mean of the numbers");
                Console.WriteLine("S - Display the smallest number");
                Console.WriteLine("L - Display the largest number");
                Console.WriteLine("F - Find number");
                Console.WriteLine("C - Clear");
                Console.WriteLine("Q - Quit");
                Console.WriteLine("Enter your choice : ");
                string cOption = (Console.ReadLine());

                if (cOption == "P" || cOption == "p")
                {
                    if (numbers.Count == 0)
                    {
                        Console.WriteLine(">>>[] - the list is empty");
                    }
                    else
                    {
                        Console.Write(">>>[ ");

                        for (int i = 0; i < numbers.Count; i++)
                        {
                            Console.Write( numbers[i] + " ," );
                        }
                        Console.WriteLine(" ]");
                    }

                }

                else if (cOption == "M" || cOption == "m")  
                {
                    if (numbers.Count == 0)
                    {
                        Console.WriteLine(">>>The list is empty ");

                    }else
                    {
                        double sum = 0;
                        for (int i = 0; i < numbers.Count; i++)
                        {
                            sum += numbers[i];
                        }
                        double mean = sum / numbers.Count;
                        Console.WriteLine($"The mean is {mean}");
                    }

                }
                else if (cOption == "A" || cOption == "a")
                {
                    Console.WriteLine("Enter your add number: ");
                    int addNumber = Convert.ToInt32(Console.ReadLine());
                    numbers.Add(addNumber);
                    Console.WriteLine($">>>Your {addNumber} was added ");
                }
                else if (cOption == "S" || cOption == "s")
                {
                    if (numbers.Count == 0)
                    {
                        Console.WriteLine(">>>the list is empty ");
                    }else
                    {
                        int smallest = numbers[0];
                        for (int i = 1; i < numbers.Count; i++)
                        {
                            if (numbers[i] < smallest)
                            {
                                smallest = numbers[i];
                            }
                        }

                        Console.WriteLine($"The smallest number is {smallest}");
                    }
                }
                else if (cOption == "L" || cOption == "l")
                {

                    if (numbers.Count == 0)
                    {
                        Console.WriteLine(">>>the list is empty ");
                    }
                    else
                    {
                        int nLargest = numbers[0];
                        for (int i = 1; i < numbers.Count; i++)
                        {
                            if (numbers[i] > nLargest)
                            {
                                nLargest = numbers[i];
                            }
                        }
                        Console.WriteLine($">>>The largest  number is {nLargest}");
                    }
                }else if (cOption == "F" || cOption =="f")
                {
                    Console.WriteLine("please enter the number you want to find:");
                    int findNumber = Convert.ToInt32(Console.ReadLine());

                    if (numbers.Contains(findNumber))
                    {
                        Console.WriteLine($">>>The number {findNumber} is in the list.");
                    }
                    else
                    {
                        Console.WriteLine($">>>The number {findNumber} is not in the list.");
                    }
                }
                else if (cOption == "C" || cOption == "c")
                {
                    numbers.Clear();
                    Console.WriteLine(">>>The list has been cleared.");
                }

                else if (cOption == "Q" || cOption == "q")
                {
                    Console.WriteLine("Quitting...");
                     bIscheck = false ;

                }
                else
                {
                    Console.WriteLine("Invalid option. Please try again.");
                }
            }
        }
    }
}