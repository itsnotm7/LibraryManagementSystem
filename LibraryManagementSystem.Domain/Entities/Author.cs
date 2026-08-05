using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagementSystem.Domain.Entities
{
    public class Author : BaseEntity
    {
        public string Name { get; set; }
        public string BIO { get; set; }
        public ICollection<BookAuth> BookAuths { get; set; }

    }
}
