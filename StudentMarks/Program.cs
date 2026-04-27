using System;

namespace StudentMarks
{
    class Program
    {
        static void Main(string[] args)
        {
            //this will display the header for the student information section
            Console.WriteLine("---Student Information---");

            Console.Write("What is your name and surname? ");
            string name = Console.ReadLine();

            Console.Write("Please enter your student ID: ");
            string studentId = Console.ReadLine();

            Console.Write("Which academic year are you in? ");
            string academicYear = Console.ReadLine();

            Console.Write("What is your Gender (M/F)? ");
            string gender = Console.ReadLine();

            double total = 0;// this variable will hold the total marks for all courses
            int totalCourses = 3;// this variable defines how many courses the student has taken, which is set to 3 for this example

            // This loop will run 3 times to get the marks for each subject
            Console.WriteLine("\n---Course Marks--- ");
            for (int i = 1; i <= totalCourses; i++)// this loop will iterate through each course, asking for the course name and mark, and validating the input
            {
                // this will ask the user for the subject name and validate the mark input
                Console.Write($"What is the name of your course {i}? : ");
                string courseName = Console.ReadLine();
                // this will validate the mark input to ensure it's a number between 0 and 100
                double mark;// this variable will hold the mark for the current course being entered
                while (true)
                {
                    Console.Write($"What mark did you get for {courseName}? : ");
                    string input = Console.ReadLine();

                    // Validation: Must be numeric AND between 0-100
                    if (double.TryParse(input, out mark) && mark >= 0 && mark <= 100)
                    {
                        //this function will add the valid mark to the total
                        total += mark;
                        break;// Exit the loop if the input is valid
                    }
                    Console.WriteLine("No, Please enter the correct mark between 0 and 100.");
                }
            }

            //this will calculate the average and determine pass/fail status
            double average = total / totalCourses;
            string status = (average >= 50) ? "PASS" : "FAIL";

            // this will display the report with a more structured format 
            Console.WriteLine("---Student Report---");
            Console.WriteLine($" Student ID: {studentId}");//
            Console.WriteLine($" Name: {name}");
            Console.WriteLine($" Gender: {gender}");
            Console.WriteLine($" Year: {academicYear}");

            // Displaying the stats
            Console.WriteLine($" Total Marks: {total:F2} / {totalCourses * 100}");
            Console.WriteLine($" Average    : {average:F2}%");

            // Final Pass/Fail with a small visual touch
            Console.Write(" Status     : ");
            if (status == "PASS")
            {
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine("PASS");
            }
            else
            {
                //this will change the text color to red for fail status
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("FAIL");
            }
          
            
            // this displays the date of report generation
            Console.WriteLine("\nThis report was created on: " + DateTime.Now.ToShortDateString());
          
        }
    }
}