using LibraryManagementSystem.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagementSystem.Domain.Entities
{
    public class Loan : BaseEntity
    {
        public int BookId { get; set; }
        public Book Book { get; set; } = null!;
        public int MemberId { get; set; }
        public Member Member { get; set; } = null!;
        public DateTime BorrowedDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime ReturnedDate { get; set; }
        public LoanStatus Status { get; set; }


    }
}
