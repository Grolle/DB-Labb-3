using System;
using System.Linq;
using Labb_3_Anropa_Databas.DTO.Student_Data;
using Labb_3_Anropa_Databas.Enums;

namespace Labb_3_Anropa_Databas.View.Courses;

public class GradeCoursePage
{
    private struct GradeData
    {
        public int CourseID;
        public int StudentID;
        public string? Grade;
    }

    #region Events
    public Action? OnWriteCancel;
    public Action? OnCancel;
    public Action<int>? OnCheckCourseID;
    public Action<int>? OnCheckStudentID;
    public Action<StudentGradeSaveData>? OnSaveGradeStudent;
    #endregion

    private readonly string[] gradePrompts =
    [
        "Type in ID of course.",
        "Type in ID of student.",
        "Type in grade of student. (A-F)"
    ];

    private static readonly string[] validGrades = ["A", "B", "C", "D", "E", "F"];

    private GradeData gradeData;
    private int cachedCourseID;
    private int cachedStudentID;
    private int step;

    public void Start()
    {
        step = 0;
        gradeData = new();
        Console.Clear();
        PrintOptions();
    }

    private void PrintOptions()
    {
        Console.WriteLine(gradePrompts[step]);
        OnWriteCancel?.Invoke();
        ListenForInput();
    }

    private void ListenForInput()
    {
        string userInput = Console.ReadLine() ?? "";
        string inputTL = userInput.Trim().ToLower();

        if (inputTL == "c")
        {
            OnCancel?.Invoke();
            return;
        }

        GradeStudent(userInput.Trim());
    }

    private void GradeStudent(string input)
    {
        switch (step)
        {
            case 0:
                if (!int.TryParse(input, out int courseID))
                {
                    InvalidInput("Course ID can only be numbers.");
                    return;
                }

                cachedCourseID = courseID;
                OnCheckCourseID?.Invoke(courseID);
                return;
            case 1:
                if (!int.TryParse(input, out int studentID))
                {
                    InvalidInput("Student ID can only be numbers.");
                    return;
                }

                cachedStudentID = studentID;
                OnCheckStudentID?.Invoke(studentID);
                return;
            case 2:
                string grade = input.ToUpper();

                if (!ValidateGrade(grade))
                {
                    InvalidInput("Grade must be one of A, B, C, D, E or F.");
                    return;
                }

                gradeData.Grade = grade;
                break;
            default:
                throw new InvalidOperationException("Grade prompt only has three steps!");
        }

        step++;

        if (step < gradePrompts.Length)
        {
            Console.Clear();
            PrintOptions();
        }
        else
            SaveGrade();
    }

    #region Validators
    private static bool ValidateGrade(string grade) => validGrades.Contains(grade);

    private void InvalidInput(string message)
    {
        Console.Clear();
        Console.WriteLine(message);
        PrintOptions();
    }
    #endregion

    #region Verification Callbacks
    public void CourseIDVerified(bool verified)
    {
        if (verified)
        {
            gradeData.CourseID = cachedCourseID;
            step++;
            Console.Clear();
        }
        else
            Console.WriteLine("Course ID you put in does not exist in database..");

        PrintOptions();
    }

    public void StudentIDVerified(bool verified)
    {
        if (verified)
        {
            gradeData.StudentID = cachedStudentID;
            step++;
            Console.Clear();
        }
        else
            Console.WriteLine("Student ID you put in does not exist in database..");

        PrintOptions();
    }
    #endregion

    private void SaveGrade()
    {
        StudentGradeSaveData saveData = new()
        {
            DbInteractionType = DBInteractionType.Update,
            SutdentID = gradeData.StudentID,
            Grade = gradeData.Grade!,
        };

        OnSaveGradeStudent?.Invoke(saveData);
    }

    public void GradeSaved(bool success)
    {
        if (success)
            Console.WriteLine("Grade saved!");
        else
            Console.WriteLine("Grade could not be saved!");

        Console.WriteLine("Press any button to go back.");
        Console.ReadKey();

        OnCancel?.Invoke();
    }
}