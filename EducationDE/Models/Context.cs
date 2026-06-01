using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EducationDE.Entities;

namespace EducationDE.Models
{
    public class Context
    {
        public static DbGiaDemoFdbContext Connect=new ();
    }
}