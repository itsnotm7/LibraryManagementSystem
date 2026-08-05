using System;
using System.Collections.Generic;
using System.Security.Principal;
using System.Text;

namespace LibraryManagementSystem.Domain.Entities
{
    public class BookAuth : BaseEntity
    {
        public int BookId { get; set; }
        public Book Book { get; set; } = null!;
        public int AuthorId { get; set; }
        public Author Author { get; set; } = null!;
    }
}

