using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagementSystem.Domain.Entities
{
    public class Member : BaseEntity
    {
        public string Name { get; set; }
        public int MemberShipNum { get; set; }
        public DateTime JoinDate { get; set; }
        public ICollection<Loan> Loans { get; set; } = new List<Loan>();

    }
}
