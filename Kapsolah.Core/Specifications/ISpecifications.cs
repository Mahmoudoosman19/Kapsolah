using Kapsolah.Core.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Kapsolah.Core.Specifications
{
    public interface ISpecifications<T> where T : BaseEntity
    {
        public Expression<Func<T, bool>> Criteria { get; set; }
        public List<Expression<Func<T,Object>>> Includes { get; set; }
        // Sorting
        public Expression<Func<T,Object>> OrderBy { get; set; }
        public Expression<Func<T,Object>> OrderByDesc { get; set; }
        // Pagination
        public int Take { get; set; }
        public int Skip { get; set; }
        public bool IsPaginationEnabled { get; set; }
    }
}
