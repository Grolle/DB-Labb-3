using System;
using System.Globalization;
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
        public int StaffID;
        public string? Grade;
        public DateTime GradeDate;
    }

    #region Events
    public Action? OnWriteCancel;
    public Action? OnCancel;
    public Action<int>? OnCheckCourseID;
    public Action<int>? OnCheckStudentID;
    public Action<int>? OnCheckStaffID;
    public Action<StudentGradeSaveData>? OnSaveGradeStudent;
    #endregion

    private readonly string[] gradePrompts =
    [
        "Type in ID of course.",
        "Type in ID of student.",
        "Type in ID of staff.",
        "Type in grade of student. (A-F)",
        "Type in date of grading. (yyyy-MM-dd)"
    ];

    private static readonly string[] validGrades = ["A", "B", "C", "D", "E", "F"];

    private GradeData gradeData;
    private int cachedCourseID;
    private int cachedStudentID;
    private int cachedStaffID;
    private int step;

    /// <summary>
    /// Resets the form and starts grading.
    /// </summary>
    public void Start()
    {
        step = 0;
        gradeData = new();
        Console.Clear();
        PrintOptions();
    }

    /// <summary>
    /// Shows the current prompt and reads the user's input.
    /// </summary>
    private void PrintOptions()
    {
        Console.WriteLine(gradePrompts[step]);
        OnWriteCancel?.Invoke();
        ListenForInput();
    }

    /// <summary>
    /// Reads input and cancels if the user types C.
    /// </summary>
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

    /// <summary>
    /// Handles one step of grading based on the current prompt.
    /// </summary>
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
                if (!int.TryParse(input, out int staffID))
                {
                    InvalidInput("Staff ID can only be numbers.");
                    return;
                }

                cachedStaffID = staffID;
                OnCheckStaffID?.Invoke(staffID);
                return;
            case 3:
                string grade = input.ToUpper();

                if (!ValidateGrade(grade))
                {
                    InvalidInput("Grade must be one of A, B, C, D, E or F.");
                    return;
                }

                gradeData.Grade = grade;
                break;
            case 4:
                if (!ValidateGradeDate(input))
                {
                    InvalidInput("Grade date must be a valid date in the format yyyy-MM-dd.");
                    return;
                }

                DateOnly gradeDate = DateOnly.ParseExact(input, "yyyy-MM-dd", CultureInfo.InvariantCulture);
                gradeData.GradeDate = gradeDate.ToDateTime(TimeOnly.MinValue);
                break;
            default:
                throw new InvalidOperationException("Grade prompt has an unexpected step!");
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
    /// <summary>
    /// Checks that the grade is one of A-F.
    /// </summary>
    private static bool ValidateGrade(string grade) => validGrades.Contains(grade);

    /// <summary>
    /// Checks that the date is valid and has the format yyyy-MM-dd.
    /// </summary>
    private static bool ValidateGradeDate(string date) => DateOnly.TryParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _);

    /// <summary>
    /// Shows an error message and repeats the current prompt.
    /// </summary>
    private void InvalidInput(string message)
    {
        Console.Clear();
        Console.WriteLine(message);
        PrintOptions();
    }
    #endregion

    #region Verification Callbacks
    /// <summary>
    /// Receives the result of the course check and continues if the course exists.
    /// </summary>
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

    /// <summary>
    /// Receives the result of the student check and continues if the student exists.
    /// </summary>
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

    /// <summary>
    /// Receives the result of the staff check and continues if the staff member exists.
    /// </summary>
    public void StaffIDVerified(bool verified)
    {
        if (verified)
        {
            gradeData.StaffID = cachedStaffID;
            step++;
            Console.Clear();
        }
        else
            Console.WriteLine("Staff ID you put in does not exist in database..");

        PrintOptions();
    }
    #endregion

    /// <summary>
    /// Creates the grade data and sends it to the service.
    /// </summary>
    private void SaveGrade()
    {
        StudentGradeSaveData saveData = new()
        {
            DbInteractionType = DBInteractionType.Update,
            StudentID = gradeData.StudentID,
            CoursesID = gradeData.CourseID,
            StaffID = gradeData.StaffID,
            Grade = gradeData.Grade!,
            GradeDate = gradeData.GradeDate,
        };

        OnSaveGradeStudent?.Invoke(saveData);
    }

    /// <summary>
    /// Shows the result of the grade save and goes back.
    /// </summary>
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
