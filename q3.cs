class Program3
{
    static void Main3()
    {
        try
        {
            Console.Write("Enter student marks: ");
 
            int marks = int.Parse(Console.ReadLine());
 
            if (marks < 0 || marks > 100)
            {
                throw new Exception("Marks must be between 0 and 100.");
            }
 
            Console.WriteLine("Student Marks: " + marks);
        }
        catch (FormatException)
        {
            Console.WriteLine("Invalid input. Please enter a number.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
        finally
        {
            Console.WriteLine("Marks validation completed.");
        }
    }
}