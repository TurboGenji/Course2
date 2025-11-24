using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

partial class Programmer
{
    public Programmer(string name="Nameless", int cash=0, string progLang = "HTML") : base(name, cash)
    {
        if (progLang == "HTML") throw new ProgrammerException("PROGRAMMER ERROR: HTML isn't programming language. Try something more original");
        this.progLang = progLang;
    }
}
