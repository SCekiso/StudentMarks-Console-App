Student Marks Checker

Project Overview
The Student Marks Checker is a C# console application designed to help students track their academic performance. 
It collects student details, captures marks for multiple courses and generates a structured report indicating whether the student has passed or failed based on their average.

Features
Student Profiling: Captures Name, Student ID, Academic Year and Gender.
Input Validation: Built-in protection to ensure marks entered are numeric and fall between 0 and 100.
Automated Calculations: Automatically calculates Total Marks and the Percentage Average.

Visual Status Indicators: This is a color-coded output:
When the studend PASSED it will show(Magenta) for averages 50% and above.
When the student FAILED it will show (Red) for averages below 50%.
Timestamps: It automatically includes the date the report was created.

How it Works
1. Run the application.
2. Enter your personal student information.
3. Input the names and marks for 3 academic courses.
4. If an invalid mark is entered for example, a letter or a number like 150, the system will prompt you until a correct mark is provided.
5. Review your final Student Report.

Tech Stack
Language: C#
Platform: .NET Console
IDE: Visual Studio

