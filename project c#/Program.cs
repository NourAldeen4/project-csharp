using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Educational_course
{
    public enum CourseLevel { Beginner, Intermediate, Advanced }
    public abstract class Person 
    {
        public string name { get; set; } 
        public int id { get; set; }

        public Person(string name, int id)
        {
            this.name = name;
            this.id = id;
        }


        public abstract string GetDetails();
    }


    public class Student : Person /*Inheritance*/
    {
        public double Grade { get; set; }
        public CourseLevel Level { get; set; }
        public Student(string name, int id, double grade, CourseLevel level)
            : base(name, id)
        {
            Grade = grade;
            Level = level;
        }

        /*Polymorphism*/
        public override string GetDetails() /*override->دى لو مش موجوده هتضطر تعمل داله للطالب وداله للمعلم 
                                             * ودا بيخلى الكود مقعد اكتر ف دا بيخلى الكود يتعامل بذكاء ويقدر يفرق بينهم */
        {
            return $"ID: {id} | Name: {name} | Grade: {Grade} | Level: {Level}";
        }

        public string tofileformat()
        {
            return $"{id},{name},{Grade},{Level}";
        }
    }

    class Program
    {
        static Student[] students = new Student[100];
        static int studentCount = 0;
        static string filePath = "students_data.txt";

        static void Main(string[] args)
        {

            LoadDataFromFile();


            int counter = 1;
            while (true)
            {
                if (counter == 1)
                {
                    Console.WriteLine("\n  Educational_course");
                    Console.WriteLine("__________________________");

                    counter++;
                }

                Console.WriteLine("1. Add a new student");
                Console.WriteLine("2. View all students");
                Console.WriteLine("3.Save data to a file");
                Console.WriteLine("4. Exit");


                Console.Write("Select the transaction number: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddStudent();
                        break;
                    case "2":
                        ShowAllStudents();
                        break;
                    case "3":
                        SaveDataToFile();
                        break;
                    case "4":
                        return;
                    default:
                        Console.WriteLine("Incorrect choice");
                        break;
                }
            }
        }
        static void AddStudent()
        {
            try
            {
                Console.Write("Student's name:");
                string name = Console.ReadLine();

                Console.Write("Identification Number (ID): ");
                int id = int.Parse(Console.ReadLine());

                Console.Write("Grade:");
                double grade = double.Parse(Console.ReadLine());

                Console.WriteLine("Choose the level (0: Beginner, 1: Intermediate, 2: Advanced):");
                CourseLevel level = (CourseLevel)int.Parse(Console.ReadLine());

                students[studentCount] = new Student(name, id, grade, level);
                studentCount++;

                Console.WriteLine("The student has been successfully added."); 
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: Please enter correct ID and grade numbers.");
            }
            catch (Exception ex)
            { /*كتب هنا ماسج عشان يقدر يتعرف على المتغير الى جوا زى ما علامه الدولار يتخليه تتعرف بردك بس ف الكاتش لازم تضيف دوت ماسج*/
                Console.WriteLine($"An unexpected error occurred: {ex.Message}");
            }
        }

        static void ShowAllStudents()
        {
            Console.WriteLine("\n--- List of registered students ---");
            if (studentCount == 0) Console.WriteLine("There are no students currently registered.");

            for (int i = 0; i < studentCount; i++)/*هنا الخطوه عشان لما تضيف طالب يزيد العدد بتاعه بدل ما كله يتكتب ف على رقم واحد*/
            {
                Console.WriteLine(students[i].GetDetails());
            }
        }

        /*File Handling*/
        static void SaveDataToFile()
        {
            try
            {
                using (StreamWriter sw = new StreamWriter(filePath))  
                {
                    for (int i = 0; i < studentCount; i++)
                    {
                        sw.WriteLine(students[i].tofileformat());
                    }
                }

                Console.WriteLine("The data was successfully saved to the file.\n");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Error in handling the file: {ex.Message}");
            }
        }

        static void LoadDataFromFile()
        {
            if (File.Exists(filePath))
            {
                try
                {
                    string[] lines = File.ReadAllLines(filePath); 
                    foreach (string line in lines)
                    {
                        string[] data = line.Split(',');
                        if (data.Length == 4)
                        {
                            students[studentCount] = new Student(
                             data[1],
                             int.Parse(data[0]),
                             double.Parse(data[2]),
                             (CourseLevel)Enum.Parse(typeof(CourseLevel), data[3]));
                            studentCount++;
                        }
                    }
                }
                catch (Exception) { } /*وظيفتها ميبقاش فيه اخطاء ودى بتاعت التراى الاخيره*/
            }
        }
    }
}