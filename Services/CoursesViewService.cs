using Labb_3_Anropa_Databas.Controllers;
using Labb_3_Anropa_Databas.DTO.Student_Data;
using Labb_3_Anropa_Databas.View;

namespace Labb_3_Anropa_Databas.Services;

public class CoursesViewService: ViewService
{

    private CourseView? courseView;
    public override void ServeView(AppView view)
    {
        if (view is not CourseView) throw new ArgumentException("Wrong view buddeh");

        courseView = view as CourseView;
        courseView!.OnRequestActiveCourses += RequestActiveCourses;
        courseView!.OnSaveGradeStudent += GradeStudent;
    }

    private void RequestActiveCourses()
    {

    }
    
    private void GradeStudent(StudentGradeSaveData data)
    {
        
    }
}
