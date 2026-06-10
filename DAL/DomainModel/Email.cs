using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.DomainModel
{
    public class Email:ModelBase
    {
        public string subj { get; set; }
        public string Reciption { get; set; }
        public string body { get; set; }
    }
}
