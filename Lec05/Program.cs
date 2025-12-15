List<int> numbers = new List<int>();
char choice = ' ';

while (choice != 'Q')
{
    if (choice == ' ')
    {
Console.WriteLine(@"
Enter choices :
P for Print
A for Add
M for Average
S for Smallest
L for Largest
F for Find
C for Clear
R for Sort
Q for Quit
");
        //هنا لو اليوزر كتب الكلمة بدل حرف هيجيب اول حرف من الكلمة ويحولها لكابيتال على اساس ان الاسترينح هو مصفوفة حروف
        choice = Console.ReadLine().ToUpper()[0];
    }

   
    if (choice == 'A')
    {
        Console.WriteLine("Enter numbers (enter any letter to switch choice):");

        while (true)
        {
            string input = Console.ReadLine();

            if (int.TryParse(input, out int num))
            {
                numbers.Add(num);
                Console.WriteLine($"{num} added");
            }
            else
            {
                choice = input.ToUpper()[0];
                break;
            }
        }
        continue;
    }


    if (choice == 'P')
    {
        if (numbers.Count == 0)
            Console.WriteLine("The list is empty");
        else
        {
            Console.Write("[ ");
            for (int i = 0; i < numbers.Count; i++)
                Console.Write(numbers[i] + " ");
            Console.WriteLine("]");
        }
    }

    if (choice == 'M')
    {
        if (numbers.Count == 0)
            Console.WriteLine("No numbers to calculate average");
        else
        {
            int sum = 0;
            for (int i = 0; i < numbers.Count; i++)
                sum += numbers[i];

            Console.WriteLine($"Average = {(double)sum / numbers.Count}");
        }
    }


    if (choice == 'S')
    {
        if (numbers.Count == 0)
            Console.WriteLine("No numbers");
        else
        {
            int smallest = numbers[0];
            for (int i = 1; i < numbers.Count; i++)
                if (numbers[i] < smallest)
                    smallest = numbers[i];

            Console.WriteLine($"Smallest = {smallest}");
        }
    }


    if (choice == 'L')
    {
        if (numbers.Count == 0)
            Console.WriteLine("No numbers");
        else
        {
            int largest = numbers[0];
            for (int i = 1; i < numbers.Count; i++)
                if (numbers[i] > largest)
                    largest = numbers[i];

            Console.WriteLine($"Largest = {largest}");
        }
    }

    if (choice == 'F')
    {
        Console.Write("Enter number to find: ");
        int numToFind = Convert.ToInt32(Console.ReadLine());

        bool found = false;
        for (int i = 0; i < numbers.Count; i++)
        {
            if (numbers[i] == numToFind)
            {
                found = true;
                break;
            }
        }

        Console.WriteLine(found ? "Number found" : "Number not found");
    }


    if (choice == 'C')
    {
        numbers.Clear();
        Console.WriteLine("List cleared");
    }


    if (choice == 'Q')
    {
        Console.WriteLine("Quitting the program");
        break;
    }

    if (choice == 'R')
    {
        if (numbers.Count == 0)
        {
            Console.WriteLine("No numbers to sort");
        }
        else
        {
            bool swapped = true;

            while (swapped)
            {
                swapped = false;

                for (int i = 0; i < numbers.Count - 1; i++)
                {
                    if (numbers[i] > numbers[i + 1])
                    {
                        int temp = numbers[i];
                        numbers[i] = numbers[i + 1];
                        numbers[i + 1] = temp;

                        swapped = true;
                    }
                }
            }

            Console.WriteLine("List sorted press P to print list");
        }
    }
    choice = ' '; 
}
