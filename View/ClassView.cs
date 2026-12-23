using System;

namespace Labb_3_Anropa_Databas.View;

public class ClassView : AppView
{

    private readonly string pageHeader = "This is the class page maddafakka";

    public override void Start()
    {
        Draw(pageHeader);
    }

        public override void Awake()
    {
        throw new NotImplementedException();
    }


    public override void Dispose()
    {
        throw new NotImplementedException();
    }
}
