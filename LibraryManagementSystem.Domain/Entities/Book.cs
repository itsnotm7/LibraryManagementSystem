using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagementSystem.Domain.Entities
{
    public class Book : BaseEntity
    {
        public string Title { get; set; }
        public int ISBN { get; set; }
        public int PublishedYear { get; set; }
        public int Copies { get; set; }
        public int GenreId { get; set; }
        public Genre Genre { get; set; } = null!;
        public Loan loan { get; set; } = null!;
        public ICollection<BookAuth> BookAuths { get; set; }
    }
}
